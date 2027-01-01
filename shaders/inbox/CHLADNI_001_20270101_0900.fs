/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp trigonometric zero-contour filaments trace vibrating square-plate standing waves across pure blackness, morphing fluidly between higher-order lobed acoustic symmetries.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float subKick = shapeAudio(uAudioSub) * 0.5;
    
    // Mode interpolation over loop time
    float t = TIME * uSpeed;
    float a = cos(t * 0.7);
    float b = sin(t * 0.5);
    
    vec2 p = uv * 3.14159265 * uScale;
    
    // Square-plate acoustic resonance formula
    float n = uModeN;
    float m = uModeM;
    float f = a * sin(n * p.x) * sin(m * p.y) + b * sin(m * p.x) * sin(n * p.y);
    
    // Analytical gradient magnitude for normalized line thickness across all modes
    float dfdx = a * n * cos(n * p.x) * sin(m * p.y) + b * m * cos(m * p.x) * sin(n * p.y);
    float dfdy = a * m * sin(n * p.x) * cos(m * p.y) + b * n * sin(m * p.x) * cos(n * p.y);
    vec2 grad = vec2(dfdx, dfdy) * 3.14159265 * uScale;
    float dist = abs(f) / max(length(grad), 0.0001);
    
    // Crisp resonant chalk filaments with sub-kick pulse
    float lineW = uLineWidth * (1.0 + subKick * 1.5);
    float filament = exp(-dist * dist / (lineW * lineW * 0.5));
    
    // Center safe zone falloff
    float centerFade = smoothstep(0.12, 0.28, length(uv));
    
    // High-contrast cyan-white electric resonance
    vec3 col = mix(vec3(0.05, 0.75, 1.0), vec3(1.0), filament * 0.7) * filament * centerFade;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
