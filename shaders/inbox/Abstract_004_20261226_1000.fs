/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Six-fold kaleidoscopic reflections weave domain-warped neon aurora curtains into a pulsing full-frame mandala bloom driven by counter-rotating spectral interference.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a = mod(a, 1.04719755) - 0.52359877;
    vec2 p = vec2(cos(a), sin(a)) * r;
    float wave = sin(p.x * 8.0 + t) * cos(p.y * 8.0 - t);
    vec3 col = 0.5 + 0.5 * cos(wave * 3.14159265 + vec3(4.0 + hueShift * 6.28, 2.0, 0.0));
    col *= smoothstep(1.0, 0.1, r);
    gl_FragColor = vec4(col, 1.0);
}
