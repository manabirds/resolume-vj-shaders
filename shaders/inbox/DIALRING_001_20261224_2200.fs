/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic concentric glowing HUD chronograph dial rings with logo safe zone.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0},
    {"NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8},
    {"NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0},
    {"NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0},
    {"NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    float audioKick = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    
    // Logo safe zone clipping
    if (r > uCenterGap) {
        for (int i = 1; i <= 8; i++) {
            if (float(i) > uRingCount) break;
            float fi = float(i);
            float ringR = uCenterGap + fi * 0.08;
            
            // Segmented ring
            float ringWidth = 0.003;
            float d = abs(r - ringR);
            float ringMask = smoothstep(ringWidth + 0.002, ringWidth, d);
            
            // Ticks
            float ticks = abs(sin(theta * uTickDensity + t * uDirection * fi));
            float tickMask = smoothstep(0.1, 0.05, ticks) * ringMask;
            
            // Arc sweeps
            float sweep = sin(theta + t * uDirection * (1.0 + fi * 0.2)) * 0.5 + 0.5;
            
            vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.9, 1.0), fi / uRingCount);
            ringCol += vec3(1.0, 0.5, 0.2) * audioKick * 0.5;
            
        	col += ringCol * (ringMask * 0.5 + tickMask * sweep * uGlow);
        }
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(lumn = max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
