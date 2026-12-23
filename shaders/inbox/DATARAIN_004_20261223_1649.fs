/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural digital data rain with tails and cyan glow", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audio = shapeAudio(uAudioHigh);
    
    vec3 col = vec3(0.0);
    float colId = floor((uv.x + 0.5) * uColumns);
    float h = hash(colId);
    
    if (h < uDensity) {
        float speed = 1.0 + h * 3.0;
        float yPos = fract(-uv.y + t * speed * 0.5 + h * 10.0);
        float head = 0.05;
        
        if (yPos < uTailLength + head) {
            float dist = yPos / (uTailLength + head);
            float intensity = pow(1.0 - dist, 2.0) * (1.0 + audio * 1.5);
            
            if (yPos < head) {
                col = vec3(1.0, 1.0, 1.0) * intensity;
            } else {
                col = vec3(0.0, 1.0, 0.6) * intensity;
            }
        }
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
