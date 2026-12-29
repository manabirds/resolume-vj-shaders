/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines with traveling electric pulses.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    
    vec2 p1 = vec2(-uPoleDist, 0.0);
    vec2 p2 = vec2(uPoleDist, 0.0);
    
    vec2 r1 = uv - p1;
    vec2 r2 = uv - p2;
    
    float theta1 = atan(r1.y, r1.x);
    float theta2 = atan(r2.y, r2.x);
    float r_sq1 = dot(r1, r1);
    float r_sq2 = dot(r2, r2);
    
    float psi = (r1.y / max(r_sq1, 0.001)) - (r2.y / max(r_sq2, 0.001));
    
    float distField = abs(sin(psi * uFieldDensity));
    float fw = max(fwidth(psi * uFieldDensity), 1e-4);
    float line = smoothstep(fw * 2.0, 0.0, distField);
    
    float pulsePos = fract(t * uPulseRate + length(uv));
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float pulse = smoothstep(0.1, 0.0, abs(fract(psi * 2.0 - t * uPulseRate) - 0.5)) * (1.0 + audio * 3.0);
    
    float intensity = (line * 0.5 + pulse) * (uGlow * 20.0);
    vec3 col = vec3(0.0, 0.8, 1.0) * intensity + vec3(0.6, 0.1, 0.9) * line * 0.3;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
