/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp analytical dipole field streamlines bow gracefully outward from glowing opposing lateral poles over pitch-black emptiness, pulsing with high-velocity magnetic flux waves curving along each outer shell.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.2 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.785398, 6.2831853);
    
    vec2 p = uv * uScale;
    float r1 = length(p - vec2(uPoleDist, 0.0));
    float r2 = length(p + vec2(uPoleDist, 0.0));
    float fieldVal = sin(uFieldDensity * log(max(r1 / max(r2, 1e-3), 1e-3)) - t * uPulseRate);
    
    float lineMask = smoothstep(0.85, 0.95, abs(fieldVal));
    vec3 col = vec3(0.0);
    if (r1 > 0.15 && r2 > 0.15) {
        col = mix(vec3(0.0, 0.7, 1.0), vec3(0.6, 0.2, 1.0), sin(p.x + t) * 0.5 + 0.5) * lineMask * (1.0 + shapeAudio(uAudioLow) * 1.5);
    }
    
    col = acesApprox(col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
