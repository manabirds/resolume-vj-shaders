/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Radial Plasma Ball",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Lightning plasma discharge ball",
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
float hash(float n) {
    return fract(sin(n) * 43758.5453123);
}

float noise(float x) {
    float i = floor(x);
    float f = fract(x);
    return mix(hash(i), hash(i + 1.0), f * f * (3.0 - 2.0 * f));
}

vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float audioSpark = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 1.5;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float accumGlow = 0.0;
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) break;
        float fi = float(i);
        float baseAngle = (fi / uArcCount) * 6.2831853;
        float perturb = (noise(r * 10.0 * uTurbulence - t * 3.0 + fi) - 0.5) * 0.4;
        float arcAngle = baseAngle + perturb;
        
        float angleDiff = abs(mod(theta - arcAngle + 3.14159, 6.2831853) - 3.14159);
        accumGlow += 0.002 / (angleDiff * r + 0.001);
    }
    
    vec3 cCyan = vec3(0.0, 0.9, 1.0);
    vec3 cViolet = vec3(0.7, 0.1, 1.0);
    vec3 col = mix(cCyan, cViolet, sin(t + r * 5.0) * 0.5 + 0.5) * accumGlow * (1.0 + audioSpark);
    
    // Edge attenuation vignette
    col *= smoothstep(uRadius, uRadius - 0.2, r);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = hueShift(col, hueShift);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
