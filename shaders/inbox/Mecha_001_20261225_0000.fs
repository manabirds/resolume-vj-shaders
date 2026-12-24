/*{ "ISFVSN": "2.0", "DESCRIPTION": "Flashy Sci-Fi Mecha reactor core with rotating gears and 3.0D normal lighting.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    uv *= uScale;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float core = 0.15 / abs(r - 0.2 - audioBoost * 0.1);
    float gears = sin(a * 12.0 + t * 4.0) * 0.5 + 0.5;
    gears *= step(0.5, r) * step(r, 1.2);
    vec3 col = vec3(0.0, 0.6, 1.0) * core * uGlow;
    col += vec3(1.0, 0.3, 0.8) * gears * (1.0 / (r + 0.1));
    col /= (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
