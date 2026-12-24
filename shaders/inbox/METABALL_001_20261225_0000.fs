/*{ "ISFVSN": "2.0", "DESCRIPTION": "Glossy liquid-chrome metaballs with analytical normals and neon rim lighting.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float sum = 0.0;
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uBlobCount) break;
        float fi = float(i);
        vec2 pos = vec2(sin(t + fi * 1.2), cos(t * 0.8 + fi * 1.5)) * 0.4;
        float r = 0.15 + audioBoost * 0.05;
        sum += (r * r) / (dot(uv - pos, uv - pos) + 0.01);
    }
    float m = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, sum);
    vec3 col = mix(vec3(0.05, 0.05, 0.1), vec3(0.0, 0.8, 1.0), m);
    col += vec3(1.0, 0.2, 0.8) * pow(m, 4.0) * uChromeContrast;
    gl_FragColor = vec4(col, 1.0);
}
