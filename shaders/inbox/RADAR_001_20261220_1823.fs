/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep with target blips",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float hash(float n) { return fract(sin(n) * 43758.5453); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x) + 3.14159265;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float rot = loopProgress * TWO_PI;
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.95, 1.0);
    
    float ringWidth = 0.005;
    float ringDist = abs(fract(r * uRings) - 0.5);
    float rings = smoothstep(ringWidth, 0.0, ringDist) * step(r, 0.48);
    col += cyan * rings * 0.4;
    
    float sweepAngle = mod(theta - rot, TWO_PI);
    float sweep = exp(-uSweepFade * sweepAngle);
    col += cyan * sweep * step(r, 0.48);
    
    float audioBoost = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 8; i++) {
        if (float(i) < uBlipCount) {
            float bR = hash(float(i) * 1.3) * 0.4 + 0.05;
            float bA = hash(float(i) * 2.7) * TWO_PI;
            vec2 bPos = vec2(cos(bA), sin(bA)) * bR;
            
            float d = length(uv - bPos);
            float blipSweep = exp(-uSweepFade * mod(bA - rot, TWO_PI));
            float blip = smoothstep(0.015, 0.0, d) * blipSweep * (1.0 + audioBoost * 2.0);
            col += vec3(1.0) * blip;
        }
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col = smoothstep(0.02, 0.08, luma) * (col / max(luma, 0.001));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
