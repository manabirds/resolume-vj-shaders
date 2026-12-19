/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial jagged plasma ball discharge overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

float noise1D(float x) {
    float i = floor(x);
    float f = fract(x);
    float u = f * f * (3.0 - 2.0 * f);
    return mix(hash12(vec2(i, 0.0)), hash12(vec2(i + 1.0, 0.0)), u);
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5) * 1.5;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25;
    float turb = uTurbulence * (1.0 + audioBoost + beatPulse);

    vec3 col = vec3(0.0);

    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) break;
        float fi = float(i);
        float baseAngle = (fi / uArcCount) * 6.2831853;
        
        float n1 = noise1D(r * 18.0 - loopT * 3.0 + fi * 7.1);
        float n2 = noise1D(r * 40.0 + loopT * 5.0 + fi * 13.7);
        float offset = (n1 * 0.6 + n2 * 0.4 - 0.5) * 0.38 * turb;
        float arcAngle = baseAngle + offset;
        
        float dAng = abs(atan(sin(theta - arcAngle), cos(theta - arcAngle)));
        float arcDist = dAng * r;
        
        float arcIntensity = 0.0035 / (arcDist * arcDist + 0.00015);
        vec3 arcCol = mix(vec3(0.1, 0.5, 1.0), vec3(0.8, 0.2, 1.0), fract(fi * 0.35));
        arcCol = mix(arcCol, vec3(0.9, 0.95, 1.0), clamp(arcIntensity * 0.2, 0.0, 1.0));
        
        col += arcCol * arcIntensity;
    }

    float coreGlow = 0.015 / (r * r + 0.008);
    col += vec3(0.4, 0.8, 1.0) * coreGlow;

    float outerFade = smoothstep(uRadius, uRadius * 0.3, r);
    col *= outerFade;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    col = rotateHue(col, hueShift);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
