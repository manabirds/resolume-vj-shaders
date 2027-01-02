/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["SCANBEAM"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp laser scan beams sweep across the darkness, trailing stretched volumetric light streaks.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float audioBoost = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 16; i++) {
        if(float(i) < uBeamCount) {
            float id = float(i);
            float angle = id * 0.785398 + sin(t * 0.5 + id) * uSpread;
            vec2 dir = vec2(cos(angle), sin(angle));
            float dist = abs(dot(uv, vec2(-dir.y, dir.x)));
            
            float phase = sin(t + id * 1.5);
            float beamInt = exp(-dist * uSharpness) * (0.5 + 0.5 * phase);
            
            vec3 beamCol = vec3(
                0.2 + 0.8 * sin(id * 1.2),
                0.8 + 0.2 * cos(id * 0.8),
                1.0
            );
            col += beamCol * beamInt * (1.0 + 2.0 * audioBoost);
        }
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if(uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
