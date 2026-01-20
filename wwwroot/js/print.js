window.generateOperativeNotePDF = function (patientData2) {
    return new Promise((resolve, reject) => {
        if (!window.jspdf) {
            reject("jsPDF is not loaded!");
            return;
        }

        const { jsPDF } = window.jspdf;
        const doc = new jsPDF();
        // Function to draw checkbox
        function drawCheckbox(doc, x, y, label, checked) {
            doc.setFont('THSarabunNew', 'normal');
            if (checked) {
                doc.rect(x, y, 5, 5, 'F'); // Filled
            } else {
                doc.rect(x, y, 5, 5); // Empty
            }
            doc.text(label, x + 7, y + 3);
        }

        function addImagesToRightPanel(doc, imageFiles) {
        console.log('addImagesToRightPanel called with:', imageFiles);

        if (!imageFiles || !Array.isArray(imageFiles) || imageFiles.length === 0) {
            console.log('No images to add');
            return;
        }

        const startX = 10;
        let currentY = 180;
        const imageWidth = 65;
        const imageHeight = 40;
        const verticalSpacing = 50;

        doc.setFontSize(10);

        // จำกัดจำนวนรูปภาพที่จะแสดง (ป้องกัน infinite loop)
        const maxImages = Math.min(imageFiles.length, 5); // แสดงได้สูงสุด 5 รูป

        for (let i = 0; i < maxImages; i++) {
            const imageFile = imageFiles[i];
            console.log(`Processing image ${i + 1}:`, imageFile);
            
            try {
                // ตรวจสอบข้อมูลพื้นฐาน
                if (!imageFile || !imageFile.imageFile) {
                    console.warn(`Image ${i + 1} has no valid data`);
                    continue;
                }

                // แปลงข้อมูลภาพ
                let base64Data;
                try {
                    if (typeof imageFile.imageFile === 'string') {
                        base64Data = imageFile.imageFile;
                    } else {
                        // แปลง ArrayBuffer/ByteArray เป็น base64
                        const bytes = new Uint8Array(imageFile.imageFile);
                        let binary = '';
                        for (let j = 0; j < bytes.length; j++) {
                            binary += String.fromCharCode(bytes[j]);
                        }
                        base64Data = btoa(binary);
                    }
                } catch (convertError) {
                    console.error(`Error converting image ${i + 1}:`, convertError);
                    continue;
                }

                // ตรวจสอบว่า base64Data มีค่าหรือไม่
                if (!base64Data || base64Data.length === 0) {
                    console.warn(`Image ${i + 1} has empty base64 data`);
                    continue;
                }

                // กำหนดรูปแบบภาพ
                let imageFormat = 'JPEG';
                let mimeType = 'image/jpeg';
                const fileName = (imageFile.fileName || '').toLowerCase();

                if (fileName.endsWith('.png') || base64Data.startsWith('data:image/png')) {
                    imageFormat = 'PNG';
                    mimeType = 'image/png';
                } else if (fileName.endsWith('.gif') || base64Data.startsWith('data:image/gif')) {
                    imageFormat = 'GIF';
                    mimeType = 'image/gif';
                } else if (fileName.endsWith('.jpg') || fileName.endsWith('.jpeg') || base64Data.startsWith('data:image/jpeg')) {
                    imageFormat = 'JPEG';
                    mimeType = 'image/jpeg';
                }

                // เพิ่ม prefix ถ้ายังไม่มี
                if (!base64Data.startsWith('data:image/')) {
                    base64Data = `data:${mimeType};base64,${base64Data}`;
                }

                // ตรวจสอบพื้นที่ก่อนเพิ่มรูปภาพ
                if (currentY + imageHeight > 260) {
                    console.log('No more space on current page');
                    break;
                }

                console.log(`Adding image ${i + 1} at position:`, startX, currentY);

                // เพิ่มรูปภาพลงใน PDF
                doc.addImage(base64Data, imageFormat, startX, currentY, imageWidth, imageHeight);
                
                // เพิ่มชื่อไฟล์ (ถ้ามี)
                // if (imageFile.fileName) {
                //     doc.setFontSize(8);
                //     const shortName = imageFile.fileName.length > 15 ? 
                //         imageFile.fileName.substring(0, 12) + '...' : imageFile.fileName;
                //     doc.text(shortName, startX, currentY + imageHeight + 5);
                //     doc.setFontSize(10);
                // }

                // อัพเดทตำแหน่งสำหรับรูปถัดไป
                currentY += verticalSpacing;

            } catch (error) {
                console.error(`Error adding image ${i + 1}:`, error);
                // ดำเนินการต่อกับรูปภาพถัดไปแทนที่จะหยุดทั้งหมด
                continue;
            }
        }

        console.log('Finished adding images');
    }

        // Load both Regular and Bold Thai fonts
        Promise.all([
            fetch('/fonts/THSarabunNew.ttf').then(response => response.arrayBuffer()),
            fetch('/fonts/THSarabunNew-Bold.ttf').then(response => response.arrayBuffer())
        ]).then(([regularFont, boldFont]) => {
            // Convert fonts to Base64
            const base64Regular = arrayBufferToBase64(regularFont);
            const base64Bold = arrayBufferToBase64(boldFont);

            // Add fonts to jsPDF virtual file system
            doc.addFileToVFS('THSarabunNew.ttf', base64Regular);
            doc.addFont('THSarabunNew.ttf', 'THSarabunNew', 'normal');

            doc.addFileToVFS('THSarabunNew-Bold.ttf', base64Bold);
            doc.addFont('THSarabunNew-Bold.ttf', 'THSarabunNew', 'bold');

            // ===== HEADER SECTION =====
            doc.setFont('THSarabunNew', 'bold');
            doc.setFontSize(16);
            doc.text("แบบขออนุญาตใช้รถยนต์โรงพยาบาลสมุทรสาคร", 105, 17, { align: 'center' });
            doc.setFont('THSarabunNew', 'bold');
            doc.setFontSize(15);
            doc.text("วันที่.........เดือน.............................พ.ศ. ...............", 105, 23, { align: 'center' });
            doc.setFont('THSarabunNew', 'normal');
            doc.text(patientData2.day, 80, 22.3, { align: 'center' });
            doc.text(patientData2.month, 105, 22.3, { align: 'center' });
            doc.text(patientData2.year, 132, 22.3, { align: 'center' });
            
            // ===== PATIENT INFORMATION SECTION =====
            // doc.setFont('THSarabunNew', 'bold');
            doc.setFont('THSarabunNew', 'normal');
            doc.setFontSize(15);
            
            doc.setDrawColor(0); // Set border color (black)
            doc.setLineWidth(0.1); // Set border thickness
            doc.rect(152, 10, 42, 22); // x, y, width, height
            doc.text("งานยานพาหนะ",162, 15);
            doc.text("เลขที่รับ.............................",155, 20);
            // doc.setFont('THSarabunNew', 'normal');
            doc.text(patientData2.id, 169, 19.4);
            // doc.setFont('THSarabunNew', 'bold');
            doc.text("วันที่...................................",155, 25);
            // doc.setFont('THSarabunNew', 'normal');
            doc.text(patientData2.jddate, 164, 24.4);
            // doc.setFont('THSarabunNew', 'bold');
            doc.text("เวลา...............................น.",155, 30);
            // doc.setFont('THSarabunNew', 'normal');
            doc.text(patientData2.jdtime, 165, 29.4);
            // doc.setFont('THSarabunNew', 'bold');
            doc.text("เรียน    ผู้อำนวยการโรงพยาบาลสมุทรสาคร", 10, 33);
            
            doc.text("ด้วยข้าพเจ้า................................................................", 33, 45);
            doc.text(patientData2.requester, 53, 44.4);
            doc.text("ตำแหน่ง...........................................................", 105, 45);
            doc.text(patientData2.position, 120, 44.4);
            doc.text("โทร..............................", 168, 45);
            doc.text(patientData2.tel, 176, 44.4);
            
            doc.text("ฝ่าย/กลุ่มงาน.......................................................................", 10, 52);
            doc.text(patientData2.department, 33, 51.4);
            doc.text("พร้อมด้วย.....................................................", 90, 52);
            doc.text(patientData2.alongwith, 108, 51.4);
            doc.text("มีความประสงค์ขออนุญาตใช้รถยนต์", 150, 52);
            
            doc.text("ไป ณ.....................................................", 10, 59);
            doc.text(patientData2.destination, 20, 58.4);
            doc.text("อำเภอ/เขต...............................", 62, 59);
            doc.text(patientData2.district, 80, 58.4);
            doc.text("จังหวัด...................................", 105, 59);
            doc.text(patientData2.province, 116, 58.4);
            doc.text("เพื่อ.........................................................", 145, 59);
            doc.text(patientData2.for1, 153, 58.4);
            
            doc.text("ในวันที่...........................................", 10, 66);
            doc.text(patientData2.startDate, 23, 65.4);
            doc.text("เวลา...................น.", 57, 66);
            doc.text(patientData2.startTime, 66, 65.4);
            doc.text("ถึงวันที่..........................................", 84, 66);
            doc.text(patientData2.endDate, 97, 65.4);
            doc.text("เวลา...................น.", 130, 66);
            doc.text(patientData2.endTime, 139, 65.4);
            doc.text("มีผู้โดยสารจำนวน..............คน", 158, 66);
            doc.text(patientData2.numPer, 186, 65.4);
            
            doc.text("สถานที่ให้พนักงานขับรถยนต์ไปรับ.......................................................................................................................................", 10, 73);
            doc.text(patientData2.location, 60, 72.4);
            doc.text("เวลา..................น.", 174, 73);
            doc.text(patientData2.locationtime, 183, 72.4);
            
            doc.text("จึงเรียนมาเพื่อโปรดพิจารณาอนุมัติ จะเป็นพระคุณ", 33, 80);
            doc.setFontSize(17);
            doc.text("กรณิไปราชการ / ประชุม / อบรม", 10, 87);
            const textWidth = doc.getTextWidth("กรณีไปราชการ / ประชุม / อบรม");
            // ขีดใต้ข้อความ
            doc.setLineWidth(0.1);
            doc.line(10, 87.5, 10 + textWidth, 87.5); // x1, y1, x2, y2
            doc.setFontSize(15);
            doc.text("ได้รับอนุญาตตามหนังสือ.........................................ลงวันที่..............................", 10, 94);
            doc.text("(กรณีเร่งด่วน)....................................................................................................", 10, 101);
            
            doc.text("(ลงชื่อ).......................................................ผู้ขออนุญาต", 125, 87);
            doc.text("(........................................................)", 133, 94);
            doc.text(patientData2.perApplicant, 138, 93.4);
            doc.text("ตำแหน่ง.........................................................................", 125, 101);
            doc.text(patientData2.perPosition, 140, 100.4);

            doc.setFontSize(17);
            doc.text("กรณีรับ - ส่งผู้ป่วย", 10, 108);
            const textWidth1 = doc.getTextWidth("กรณีรับ - ส่งผู้ป่วย");
            // ขีดใต้ข้อความ
            doc.setLineWidth(0.2);
            doc.line(10, 108.5, 10 + textWidth1, 108.5); // x1, y1, x2, y2
            doc.setFontSize(15);
            doc.text("ชื่อผู้ป่วย...................................................................................................ช่วยด้วยโรค........................................................................................", 10, 115);
            doc.text("ฝ่าย / กลุ่ม / หอผู้ป่วย........................................................................................................................................................................................", 10, 122);
            doc.text("ค่าบริหารรถยนต์พยาบาล (  ) ยกเว้นเนื่องจาก...................................................................................................................................................", 10, 129);
            doc.text("(  ) ชำระเงินแล้วตามใบเสร็จรับเงิน เล่มที่..........................................................เลขที่............................................", 48, 136);
            doc.text("ลงวันที่...............................................จำนวนเงิน.........................บาท พยาบาลประจำรถ......................................", 48, 143);
            doc.text("อื่น ๆ........................................................................................................................................................................", 48, 150);
            
            doc.setFontSize(17);
            doc.text("อนุญาต", 125, 157);
            const textWidth2 = doc.getTextWidth("อนุญาต");
            // ขีดใต้ข้อความ
            doc.setLineWidth(0.2);
            doc.line(125, 157.5, 125 + textWidth2, 157.5); // x1, y1, x2, y2
            doc.setFontSize(15);
            doc.text("(ลงชื่อ)...............................................ผู้อนุญาต", 133, 164);
            doc.text("(...............................................................................)", 129, 171);
            doc.text("ตำแหน่ง......................................................................", 127, 178);
            doc.text("วันที่.........................................................", 137, 185);
            doc.text(patientData2.jddate, 148, 184.4);

            
            doc.setFontSize(17);
            doc.text("ช่องบันทึก โอที,ค่าอาหาร", 13, 164);
            doc.setFontSize(15);
            doc.text("(เฉพาะพนักงานขับรถยนต์)", 57, 164);
            const textWidth3 = doc.getTextWidth("เฉพาะพนักงานขับรถยนต์");
            // ขีดใต้ข้อความ
            doc.setLineWidth(0.1);
            doc.line(57, 164.5, 57 + textWidth3, 164.5); // x1, y1, x2, y2
            doc.setDrawColor(0); // Set border color (black)
            doc.setLineWidth(0.1); // Set border thickness
            doc.rect(10, 166, 100, 13); // x, y, width, height
            doc.text(patientData2.ot, 15, 171.4);
            if (patientData2.ot == "โอที") {
                doc.text(patientData2.price, 23, 171.4); doc.text("ชั่วโมง", 28, 171.4);
            } else if (patientData2.ot == "วันหยุดโอที") {
                doc.text(patientData2.price, 35, 171.4); doc.text("ชั่วโมง", 40, 171.4);
            }
            
            
            doc.text("ผู้ตรวจสอบ...........................................................", 13, 186);
            
            doc.text("บันทึก งานยานพาหนะ โรงพยาบาลสมุทรสาคร", 105, 193, { align: 'center' });
            doc.setDrawColor(0); // Set border color (black)
            doc.setLineWidth(0.1); // Set border thickness
            doc.rect(10, 195, 94, 9); // x, y, width, height
            doc.text("สำหรับหัวหน้างาน", 55, 201, { align: 'center' });
            doc.setDrawColor(0); // Set border color (black)
            doc.setLineWidth(0.1); // Set border thickness
            doc.rect(104, 195, 94, 9); // x, y, width, height
            doc.text("สำหรับพนักงานขับรถยนต์", 155, 201, { align: 'center' });
            doc.setDrawColor(0); // Set border color (black)
            doc.setLineWidth(0.1); // Set border thickness
            doc.rect(10, 204, 94, 54); // x, y, width, height
            doc.text("สำหรับหัวหน้างาน", 55, 201, { align: 'center' });
            doc.text("ใช้รถยนต์.................................................................................", 13, 211);
            if (patientData2.cartype == "1") {
                xxx = 'รถแอมบูแลนซ์';
            } else if (patientData2.cartype == "2") {
                xxx = 'รถบัส';
            } else if (patientData2.cartype == "3") {
                xxx = 'รถตู้';
            } else if (patientData2.cartype == "4") {
                xxx = 'รถกะบะ';
            } else if (patientData2.cartype == "5") {
                xxx = 'รถ 7 ที่นั่ง';
            }
            else{
                xxx = '';
            }
            doc.text(xxx, 30, 210.4);
            doc.text("หมายเลขทะเบียน....................................................................", 13, 218);
            doc.text(patientData2.garagecarregistration, 40, 217.4);
            doc.text("พนักงานขับรถต์.......................................................................", 13, 225);
            doc.text(patientData2.imageempname, 38, 224.4);
            doc.text("(ลงชื่อ)..............................................................", 33, 232);
            doc.text("(................................................................)", 38, 239);
            doc.text(patientData2.head, 50, 238.4);
            doc.text("ตำแหน่ง.............................................................", 32, 246);
            doc.text(patientData2.empposition, 47, 245.4);
            doc.text("วันที่..............................................................", 36, 253);
            doc.text(patientData2.jddate, 45, 252.4);
            
            
            doc.setDrawColor(0); // Set border color (black)
            doc.setLineWidth(0.1); // Set border thickness
            doc.rect(104, 204, 94, 54); // x, y, width, height
            doc.text("สำหรับพนักงานขับรถยนต์", 155, 201, { align: 'center' });
            doc.text("ออกจากโรงพยาบาลวันที่............................................................", 108, 211);
            doc.text(patientData2.issueDate, 148, 210.4);
            doc.text("เวลา..................น. เลขไมล์ก่อนออก...........................................", 108, 218);
            doc.text(patientData2.issueTime, 116, 217.4);
            doc.text(patientData2.mileageOut, 158, 217.4);
            doc.text("กลับถึงโรงพยาบาลวันที่..............................................................", 108, 225);
            doc.text(patientData2.returnDate, 148, 224.4);
            doc.text("เวลา..................น. เลขไมล์ก่อนออก...........................................", 108, 232);
            doc.text(patientData2.returnTime, 116, 231.4);
            doc.text(patientData2.mileageBack, 160, 231.4);
            doc.text("จำนวนน้ำมัน.......................ลิตร เป็นเงิน..........................บาท", 108, 239);
            // doc.text(patientData2.numOil, 126, 238.4);
            // doc.text(patientData2.price, 165, 238.4);
            doc.text("ลงชื่อพนักงาน.....................................................พชร.", 112, 246);
            doc.text(patientData2.imageempname1, 135, 245.4);
            doc.text("วันที่......................................................", 122, 253);
            doc.text(patientData2.update, 131, 252.4);
            
            doc.text("หมายเหตุ", 13, 265);
            const textWidth4 = doc.getTextWidth("หมายเหตุ");
            // ขีดใต้ข้อความ
            doc.setLineWidth(0.2);
            doc.line(13, 265.5, 13 + textWidth4, 265.5); // x1, y1, x2, y2
            doc.text("ผู้ขอใช้รถยนต์โปรดขออนุญาตก่อนล่วงหน่้า 1 วันเป็นต้นไป และ ", 28, 265);
            doc.text("ให้หัวหน้างานลงนามรับรองด้วยทุกครั้ง", 118, 265);
            const textWidth5 = doc.getTextWidth("ให้หัวหน้างานลงนามรับรองด้วยทุกครั้ง");
            // ขีดใต้ข้อความ
            doc.setLineWidth(0.3);
            doc.line(118, 265.5, 118 + textWidth5, 265.5); // x1, y1, x2, y2
            doc.text('"กรณียกเลิกการขอใช้รถยนต์ขอให้แจ้ง งานยานพาหนะทราบโดยด่วน!!! โทร 5114 , 5116"', 13, 272);

            doc.text("**********************บริการทุกระดับ ประทับใจ รวดเร็วปลอดภัยเมื่อใช้บริการ********************", 105, 287, { align: 'center' });
            doc.setDrawColor(0); // Set border color (black)
            doc.setLineWidth(0.1); // Set border thickness
            doc.rect(30, 280, 150, 10); // x, y, width, height


            
            // Generate the PDF as Blob
            const pdfBlob = doc.output('blob');
            resolve(URL.createObjectURL(pdfBlob));
        }).catch(error => {
            console.error("Error loading fonts:", error);
            reject(error);
        });
    });
};

// Helper function to convert array buffer to base64
function arrayBufferToBase64(buffer) {
    let binary = '';
    const bytes = new Uint8Array(buffer);
    const len = bytes.byteLength;
    for (let i = 0; i < len; i++) {
        binary += String.fromCharCode(bytes[i]);
    }
    return window.btoa(binary);
}

