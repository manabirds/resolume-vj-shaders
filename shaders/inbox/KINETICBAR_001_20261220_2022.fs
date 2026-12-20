/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Kinetic Lighting Rig",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic stage lighting rig overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdCapsule(vec2 p, vec2 a, vec2 b, float r) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h) - r;
}

vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.0;
    
    vec3 accumCol = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) break;
        float fi = float(i);
        float xPos = (fi + 0.5) * (uSpread / uBarCount);
        float tilt = sin(t + fi * 0.5) * 0.25;
        float yCenter = sin(t * 1.3 + fi * 0.8) * 0.3;
        
        vec2 a = vec2(xPos - tilt, yCenter - 0.15);
        vec2 b = vec2(xPos + tilt, yCenter + 0.15);
        
        float dist = sdCapsule(p, a, b, 0.012);
        float chase = step(0.3, sin(t * 3.0 + fi * 0.7 - uStrobe * 10.0));
        float glow = 0.003 / (max(dist, 0.0001) + 0.002) * chase;
        
        vec3 coreColor = vec3(1.0, 0.95, 0.8);
        vec3 outerGlow = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.5, 0.0), sin(fi + t) * 0.5 + 0.5);
        
        accumCol += (coreColor * smoothstep(0.01, 0.0, dist) + outerGlow * glow) * (1.0 + audioBoost);
    }
    
    // ACES tonemapping
    vec3 col = (accumCol * (2.51 * accumCol + 0.03)) / (accumCol * (2.43 * accumCol + 0.59) + 0.14);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = hueShift(col, hueShift);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
