/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Glossy 3D candy hearts and twinkling stars bounce playfully with high-specular plastic lighting.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "audioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float cardioidSdf(vec2 p) {
    p.y -= 0.15;
    float a = atan(p.x, p.y);
    float r = length(p);
    float b = 0.6 + 0.1 * sin(a * 2.0);
    return r - (0.5 + 0.2 * cos(a * 3.0));
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    float t = mod(TIME * speed * 0.5, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 2.0) * audioGain;
    vec2 p = uv + vec2(sin(t), cos(t * 1.3)) * 0.2;
    float d = cardioidSdf(p * (1.0 - bass * 0.15));
    float shapeMask = smoothstep(0.02, 0.0, d);
    vec3 baseCol = vec3(1.0, 0.4, 0.7) + vec3(sin(hueShift * 6.28), cos(hueShift * 6.28), 0.0);
    vec3 col = baseCol * shapeMask * glow;
    float specular = pow(clamp(1.0 - length(p - vec2(-0.1, 0.15)), 0.0, 1.0), 16.0);
    col += vec3(1.0) * specular * 1.5;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
