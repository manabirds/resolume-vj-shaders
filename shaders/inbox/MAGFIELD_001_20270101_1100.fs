/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp analytical dipole field lines arch symmetrically between twin separated magnetic poles, carrying brisk pole-to-pole flux pulses through stark empty pitch blackness.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
    vec2 p2 = vec2(uPoleDist * 0.5, 0.0);
    
    float r1 = length(uv - p1);
    float r2 = length(uv - p2);
    float psi = uv.y / (r1 * r1 * r1) - uv.y / (r2 * r2 * r2);
    
    float fieldVal = abs(sin(psi * uFieldDensity + t * uPulseRate));
    float lineW = fwidth(psi);
    float arc = smoothstep(0.15 + lineW, 0.0, fieldVal);
    
    float distFalloff = 1.0 / (1.0 + r1 * r2 * 4.0);
    vec3 col = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.2, 0.8), psi * 0.5 + 0.5);
    col *= arc * distFalloff * uGlow * (1.0 + shapeAudio(uAudioLow) * 2.0);
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
