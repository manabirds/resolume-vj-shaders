/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin magnetic poles emit symmetrical curved vector field lines that pulse rhythmic blue energy packets outward across a pitch-black void under Layer3 blend rules.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
    vec2 p2 = vec2(uPoleDist * 0.5, 0.0);
    vec2 d1 = uv - p1;
    vec2 d2 = uv - p2;
    
    float r1 = max(dot(d1, d1), 1e-4);
    float r2 = max(dot(d2, d2), 1e-4);
    
    float psi = (d1.y / r1) - (d2.y / r2);
    float fieldVal = sin(psi * uFieldDensity + t * uPulseRate + audioBoost * 3.0);
    
    float lineMask = abs(fieldVal) / max(fwidth(psi * uFieldDensity), 1e-4);
    float intensity = smoothstep(0.8, 0.0, lineMask) * uGlow;
    
    float pulse = sin(sqrt(r1 * r2) * 20.0 - t * 4.0);
    intensity += max(0.0, pulse) * 0.5 * (1.0 + audioBoost);
    
    vec3 col = vec3(0.05, 0.6, 1.0) * intensity;
    col += vec3(0.8, 0.9, 1.0) * pow(intensity, 3.0);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
