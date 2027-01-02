/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-scale Truchet tiles weave glowing dual-arc circuit pathways over pure black emptiness, guiding luminous pulse packets smoothly around shifting modular bends.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapeAudio(uAudioLow) + shapeAudio(audioBass) * 0.7;
    
    vec3 col = vec3(0.0);
    for (int s = 0; s < 2; s++) {
        float scale = uScale * (s == 0 ? 1.0 : 2.0);
        float weight = (s == 0) ? 1.0 : uMultiScale;
        if (weight <= 0.01) continue;
        
        vec2 st = uv * scale;
        vec2 id = floor(st);
        vec2 gv = fract(st);
        
        float h = hash21(id);
        if (h > 0.5) gv.x = 1.0 - gv.x;
        
        float d1 = abs(length(gv) - 0.5);
        float d2 = abs(length(gv - 1.0) - 0.5);
        float d = min(d1, d2);
        
        float arcAng = (d1 < d2) ? atan(gv.y, gv.x) : atan(gv.y - 1.0, gv.x - 1.0);
        float pulse = sin(arcAng * 4.0 - t * 4.0 + h * 6.2831853);
        float spark = pow(max(pulse, 0.0), 6.0) * (1.5 + bass * 3.0);
        
        float fw = max(fwidth(d), 1e-4);
        float line = smoothstep(uLineWidth + fw, uLineWidth - fw, d);
        
        vec3 cCyan = vec3(0.05, 0.8, 1.0);
        vec3 cAmber = vec3(1.0, 0.6, 0.1);
        vec3 tileCol = mix(cCyan, cAmber, h);
        
        col += (tileCol * line * 0.7 + vec3(1.0) * spark * line) * weight;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
