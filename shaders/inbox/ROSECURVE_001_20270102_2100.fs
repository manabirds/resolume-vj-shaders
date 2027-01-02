/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["ROSECURVE"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing multi-petaled polar rose curve blooms into an intricate lotus mandala against the black void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float audioBoost = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 5; i++) {
        if(float(i) < uLayers) {
            float signVal = (mod(float(i), 2.0) == 0.0) ? 1.0 : -1.0;
            float layerRot = theta + signVal * t * 0.5;
            float radius = 0.35 + 0.05 * float(i);
            float rose = abs(r - radius * abs(cos(uPetals * layerRot)));
            
            vec3 layerCol = vec3(0.0);
            if(i == 0) layerCol = vec3(0.0, 0.9, 1.0);
            else if(i == 1) layerCol = vec3(1.0, 0.1, 0.7);
            else if(i == 2) layerCol = vec3(1.0, 0.8, 0.2);
            else layerCol = vec3(1.0, 1.0, 1.0);
            
            float intensity = uGlow / (rose + 0.005) * (1.0 + 1.5 * audioBoost);
            col += layerCol * intensity;
        }
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if(uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragCoord;
    gl_FragColor = vec4(col, alpha);
}
