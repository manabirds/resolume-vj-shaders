/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float sdNgon(vec2 p, float r, float n) {
    float a = atan(p.x, p.y) + 3.14159265;
    float b = TWO_PI / n;
    return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float audioBoost = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 12; i++) {
        float z = float(i) / 12.0;
        float progress = fract(z - loopProgress);
        float scale = exp(progress * 3.0) * 0.05;
        
        float angle = progress * uTwist * 3.14;
        mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
        vec2 p = rot * (uv / scale);
        
        float d = abs(sdNgon(p, 1.0, floor(uSides))) - uFrameWidth;
        float frameGlow = smoothstep(0.05, 0.0, d) * progress;
        
        vec3 frameCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.1, 1.0), progress);
        col += frameCol * frameGlow * (1.0 + audioBoost * 1.5);
    }
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col = smoothstep(0.02, 0.08, luma) * (col / max(luma, 0.001));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
