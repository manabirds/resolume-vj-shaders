/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Thick iridescent liquid silk billows diagonally across a toroidal phase manifold, folding vivid neon highlights through smooth cyclic trigonometric currents.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 p = uv * 2.0 + vec2(cos(t * 0.5), sin(t * 0.3));
    float w = sin(p.x + cos(p.y + t)) + cos(p.y - sin(p.x - t));
    vec3 col = 0.5 + 0.5 * cos(w * 3.14159265 + vec3(0.0 + hueShift * 6.28, 2.0, 4.0));
    col *= 1.2 - 0.3 * length(uv);
    gl_FragColor = vec4(col, 1.0);
}
