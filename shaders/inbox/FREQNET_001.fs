/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Frequency Constellation Nodes with Safe Mask",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define MAX_NODES 10

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSeg(vec2 p, vec2 a, vec2 b, out float h) {
    vec2 pa = p - a, ba = b - a;
    h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float kick = shapeAudio(uAudioLow);
    
    vec2 nodes[MAX_NODES];
    for (int i = 0; i < MAX_NODES; i++) {
        float fi = float(i);
        float ang = fi * (6.2831853 / float(MAX_NODES)) + loopT * 0.4;
        float rad = 0.35 + 0.25 * sin(loopT + fi * 2.1);
        nodes[i] = vec2(cos(ang), sin(ang)) * rad;
    }
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < MAX_NODES; i++) {
        for (int j = i + 1; j < MAX_NODES; j++) {
            float dNode = length(nodes[i] - nodes[j]);
            if (dNode < uLinkDist) {
                float h;
                float d = sdSeg(uv, nodes[i], nodes[j], h);
                float edgeAlpha = 1.0 - (dNode / uLinkDist);
                float line = 1.0 - smoothstep(0.0, max(fwidth(d) * 1.5, 0.002), d);
                
                float pulsePos = fract(loopT * uPulseSpeed * 0.15 + float(i + j) * 0.2);
                float pulse = exp(-abs(h - pulsePos) * 30.0);
                
                vec3 edgeCol = mix(vec3(0.1, 0.5, 1.0), vec3(0.0, 1.0, 0.8), h) * edgeAlpha;
                col += edgeCol * (line * 0.8 + exp(-d * 40.0) * 0.3 * uGlow);
                col += vec3(1.0) * pulse * line * 1.5 * (1.0 + kick);
            }
        }
        
        float dn = length(uv - nodes[i]);
        col += vec3(0.4, 0.8, 1.0) * (0.003 / (dn + 0.002)) * uGlow;
        float ring = abs(dn - 0.035);
        col += vec3(0.8, 0.9, 1.0) * (1.0 - smoothstep(0.0, 0.006, ring)) * 0.5;
    }
    
    float safe = smoothstep(uCenterDim * 0.6, uCenterDim, length(uv));
    col *= safe;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
