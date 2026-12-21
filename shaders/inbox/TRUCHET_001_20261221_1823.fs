/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Truchet tile dual-arc circuits on pure pitch-black background with wide negative space for Layer 3 LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
} 

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 st = uv * uScale;
    vec2 ip = floor(st);
    vec2 fp = fract(st);
    
    float h = hash21(ip);
    if (h > 0.5) fp.x = 1.0 - fp.x;
    
    float d1 = abs(length(fp) - 0.5);
    float d2 = abs(length(fp - 1.0) - 0.5);
    float d = min(d1, d2);
    
    float arcDist = abs(d - 0.5);
    float line = smoothstep(uLineWidth, uLineWidth - 0.02, arcDist);
    
    float pulseAngle = atan(fp.y - 0.5, fp.x - 0.5);
    float pulse = sin(pulseAngle * 4.0 - t * 6.28318 + h * 10.0);
    pulse = smoothstep(0.7, 1.0, pulse);
    
    float audio = shapeAudio(uAudioLow);
    vec3 col = vec3(0.0, 0.9, 1.0) * line + vec3(1.0, 0.3, 0.8) * line * pulse * (1.0 + audio * 2.0);
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
