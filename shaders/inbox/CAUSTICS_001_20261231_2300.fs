/*{ "ISFVSN": "2.0", "DESCRIPTION": "Iterative domain warping simulates brilliant optical crystal refraction patterns with separated RGB spatial phase offsets and razor-thin bright caustic veins.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    vec2 p = uv;
    for (int i = 0; i < 3; i++) {
        p += vec2(sin(p.y + t + float(i)), cos(p.x - t - float(i))) * uWarp;
    }
    float causticR = 1.0 / (abs(sin(p.x) + cos(p.y)) + 0.05);
    float causticG = 1.0 / (abs(sin(p.x + uDispersion) + cos(p.y - uDispersion)) + 0.05);
    float causticB = 1.0 / (abs(sin(p.x - uDispersion) + cos(p.y + uDispersion)) + 0.05);
    vec3 col = vec3(causticR, causticG, causticB) * 0.15 * uGlow * (1.0 + audioMod);
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
