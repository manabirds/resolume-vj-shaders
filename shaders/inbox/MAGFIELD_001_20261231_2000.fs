/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines radiate between twin poles separated by adjustable distances, pulsing with energetic flux packets.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
    vec2 p2 = vec2(uPoleDist * 0.5, 0.0);
    
    vec2 r1 = uv - p1;
    vec2 r2 = uv - p2;
    float d1 = length(r1);
    float d2 = length(r2);
    
    float psi = r1.y / max(d1 * d1, 0.001) - r2.y / max(d2 * d2, 0.001);
    psi *= uFieldDensity;
    
    float pattern = abs(fract(psi - t * uPulseRate) - 0.5);
    float lineDist = pattern / max(fwidth(psi), 1e-4);
    
    float fieldGlow = uGlow / (lineDist + 0.05);
    fieldGlow *= (1.0 + audioKick * 2.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.9, 1.0) * fieldGlow;
    col += vec3(0.5, 0.1, 0.9) * fieldGlow * 0.5;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
