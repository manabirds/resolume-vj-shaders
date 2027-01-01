/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer4 / Main Visual] Full-frame rounded light arches recede down an endless symmetrical corridor, casting shimmering elongated reflections across dark micro-rippled puddles covering a glossy mirror floor.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.6, "MAX": 2.5 },
    { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdArch(vec2 p, float w, float h) {
    p.x = abs(p.x);
    float dBox = max(p.x - w, p.y - h);
    float dRound = length(max(vec2(p.x - (w - 0.3), p.y - (h - 0.3)), 0.0)) - 0.3;
    return (p.y > h - 0.3 && p.x > w - 0.3) ? dRound : dBox;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float kick = shapeAudio(uAudioLow) * 0.5;
    float shimmer = shapeAudio(uAudioHigh) * 0.3;
    
    // Separate floor reflection with puddle ripple micro-distortion
    bool isFloor = uv.y < 0.0;
    vec2 p = uv;
    if (isFloor) {
        float ripple = sin(uv.x * 40.0 + TIME * 3.0) * cos(uv.y * 30.0) * uReflectBlur;
        p.y = -uv.y + ripple;
    }
    
    vec3 col = vec3(0.01, 0.015, 0.03);
    float zTravel = mod(TIME * uSpeed * 2.0, uArchSpacing);
    
    // Perspective arcade slices
    for (int i = 1; i <= 24; i++) {
        float z = float(i) * uArchSpacing - zTravel;
        if (z <= 0.2) continue;
        
        float proj = 1.0 / (z * uScale);
        vec2 sliceUV = p * z * uScale;
        
        // Rounded arch contour
        float d = abs(sdArch(sliceUV, 1.1, 1.4)) - 0.035;
        float glowDist = max(d, 0.001);
        float archLine = exp(-glowDist * 40.0) + (0.012 / glowDist) * uGlow;
        
        // Lighting waves along depth
        float archPhase = mod(float(i) * 0.15 - TIME * uSpeed * 0.5, 1.0);
        vec3 archCol = mix(vec3(0.0, 0.85, 1.0), vec3(0.9, 0.1, 0.85), archPhase);
        archCol += vec3(0.5, 0.7, 1.0) * kick;
        
        float atten = exp(-z * uFogDensity) * (proj * 0.85);
        float floorDamp = isFloor ? 0.45 * (1.0 - exp(-abs(uv.y) * 8.0)) : 1.0;
        
        col += archCol * archLine * atten * floorDamp;
    }
    
    // Specular center wet floor streak
    if (isFloor) {
        float streak = exp(-abs(uv.x) * 12.0) * exp(-abs(uv.y) * 2.0) * (0.3 + kick * 0.4 + shimmer);
        col += vec3(0.2, 0.6, 1.0) * streak;
    }
    
    // Tone mapping
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
