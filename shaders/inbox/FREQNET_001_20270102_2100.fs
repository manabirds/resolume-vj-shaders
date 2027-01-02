/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["FREQNET"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An interconnected constellation of glowing frequency nodes transmits bright data pulses along dynamic links.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    
    if(r < uCenterDim) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float audioBoost = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    
    const int MAX_NODES = 8;
    vec2 nodes[8];
    for(int i = 0; i < 8; i++) {
        float id = float(i);
        float angle = t + id * 0.785398;
        float rad = 0.4 + 0.2 * sin(t * 0.5 + id);
        nodes[i] = vec2(rad * cos(angle), rad * sin(angle));
    }
    
    for(int i = 0; i < 8; i++) {
        float dNode = length(uv - nodes[i]);
        col += vec3(0.0, 0.9, 1.0) * smoothstep(0.03, 0.005, dNode) * (1.0 + 2.0 * audioBoost);
        
        for(int j = i + 1; j < 8; j++) {
            float dLink = length(nodes[i] - nodes[j]);
            if(dLink < uLinkDist) {
                vec2 pa = uv - nodes[i], ba = nodes[j] - nodes[i];
                float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
                float dLine = length(pa - ba * h);
                float pulse = sin(t * uPulseSpeed + float(i + j));
                col += vec3(0.2, 0.6, 1.0) * (0.01 / (dLine + 0.005)) * (0.5 + 0.5 * pulse);
            }
        }
    }
    
    col = acesApprox(col) * uGlow;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if(uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
