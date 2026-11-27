document.addEventListener('DOMContentLoaded', () => {
    const navItems = document.querySelectorAll('.sidebar-nav .nav-item');
    const views = document.querySelectorAll('.content-body .view-section');
    const goToBuilderBtn = document.getElementById('go-to-builder');

    // دالة التبديل بين الواجهات الرئيسية في الـ Layout
    function switchView(targetId) {
        navItems.forEach(nav => {
            if (nav.getAttribute('data-target') === targetId) {
                nav.classList.add('active');
            } else {
                nav.classList.remove('active');
            }
        });

        views.forEach(view => {
            if (view.id === targetId) {
                view.classList.add('active');
            } else {
                view.classList.remove('active');
            }
        });
    }

    // ربط الضغط على عناصر القائمة الجانبية بتغيير العرض
    navItems.forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();
            const targetId = item.getAttribute('data-target');
            switchView(targetId);
        });
    });

    // زر الاختصار للانتقال من لوحة التحكم إلى منشئ الدورات
    if (goToBuilderBtn) {
        goToBuilderBtn.addEventListener('click', () => {
            switchView('builder-view');
        });
    }

    // إدارة خطوات معالج إنشاء الدورة (Wizard Steps)
    const nextBtns = document.querySelectorAll('.next-step-btn');
    const prevBtns = document.querySelectorAll('.prev-step-btn');
    const wizardSteps = document.querySelectorAll('.wizard-steps .step');
    const stepContents = document.querySelectorAll('.step-content');

    function switchWizardStep(stepNumber) {
        stepContents.forEach(content => content.classList.remove('active'));
        const targetContent = document.getElementById(`content-step-${stepNumber}`);
        if (targetContent) targetContent.classList.add('active');

        wizardSteps.forEach(step => {
            const sNum = step.getAttribute('data-step');
            if (sNum <= stepNumber) {
                step.classList.add('active');
            } else {
                step.classList.remove('active');
            }
        });
    }

    nextBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            const nextStep = btn.getAttribute('data-next');
            switchWizardStep(nextStep);
        });
    });

    prevBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            const prevStep = btn.getAttribute('data-prev');
            switchWizardStep(prevStep);
        });
    });

    // زر إرسال الدورة للمراجعة النهائية
    const submitCourseBtn = document.getElementById('submit-course');
    if (submitCourseBtn) {
        submitCourseBtn.addEventListener('click', () => {
            alert('Congratulations! Your course has been successfully submitted for review.');
            switchView('dashboard-view');
        });
    }
});