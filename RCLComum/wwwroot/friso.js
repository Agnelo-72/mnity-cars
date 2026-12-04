// Desloca a lista do friso para a esquerda ou para a direita
export function deslizar(elemento, deslocamento) {
    elemento.scrollBy({ left: deslocamento, behavior: 'smooth' });
}
