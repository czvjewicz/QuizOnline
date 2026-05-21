document.addEventListener("DOMContentLoaded", function () {
    document.getElementById("submit-btn").addEventListener("click", function () {
        const questions = document.querySelectorAll(".question");
        let score = 0;

        questions.forEach(q => {
            q.classList.remove("correct", "incorrect"); // reset
            const correct = parseInt(q.dataset.correct);
            const selected = q.querySelector('input[type="radio"]:checked');

            if (selected && parseInt(selected.value) === correct) {
                score++;
                q.classList.add("correct");
            } else {
                q.classList.add("incorrect");
            }
        });

        // Poprawiona linia z backtickami
        document.getElementById("result").innerText = Twój wynik: ${ score } / ${questions.length};
    });
});