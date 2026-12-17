/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 acesFilm(vec3 x) {
    float a = 2.51;
    float b = 0.03;
    float c = 2.43;
    float d = 0.59;
    float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * speed, 8.0) * (6.2831853 / 8.0);
    vec3 col = vec3(0.0);
    float audioMod = 1.0 + uAudioLow * 0.8 + audioBass * 0.8;
    for (float i = 0.0; i < 16.0; i++) {
        if (i >= uBeamCount) break;
        float angle = (i / uBeamCount) * 3.14159265 + t * (mod(i, 2.0) == 0.0 ? 0.5 : -0.3);
        vec2 dir = vec2(cos(angle), sin(angle));
        float d = abs(dot(uv, vec2(-dir.y, dir.x)));
        float phaseOffset = i * 1.618;
        float pulse = sin(t * 2.0 + phaseOffset) * 0.5 + 0.5;
        float intensity = uSpread / (d * uSharpness * (1.0 + pulse * 0.5) * audioMod + 0.02);
        vec3 beamCol = 0.5 + 0.5 * cos(6.2831853 * (i / uBeamCount + vec3(0.0, 0.33, 0.67) + hueShift));
        col += beamCol * pow(intensity, 1.5) * (0.8 + 0.4 * pulse);
    }
    col *= primaryColor.rgb * 1.5;
    col = acesFilm(col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
