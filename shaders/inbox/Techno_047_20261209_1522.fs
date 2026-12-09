/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Industrial Brutalist Blast Gate & Structural Truss Overlay",
  "CREDIT": "Resolume Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "trussDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "metalTone", "TYPE": "color", "DEFAULT": [0.25, 0.28, 0.32, 1.0] }
  ]
}*/

float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sceneSDF(vec2 p, float t, float beat) {
    vec2 ap = abs(p);
    
    // Sliding blast gates (upper/lower & left/right opening based on beat & audio)
    float open = gateOpening * 0.4 + beat * 0.25 + audioBass * 0.2;
    vec2 gp = ap - vec2(0.55 + open, 0.35 + open * 0.6);
    float gates = sdBox(gp, vec2(0.35, 0.22));
    
    // Heavy interlocking corner monoliths
    vec2 mp = ap - vec2(0.9, 0.65);
    float monoliths = sdBox(mp, vec2(0.2, 0.35));
    
    // Diagonal cross-truss support framing
    vec2 tp = ap;
    float diag = abs(tp.x + tp.y - 0.75) - 0.035;
    float diag2 = abs(tp.x - tp.y - 0.45) - 0.035;
    float trusses = min(diag, diag2);
    
    // Hexagonal circuit rhythm border
    float rib = abs(sin(tp.x * trussDensity + t)) * 0.04;
    float border = abs(max(ap.x * 0.8, ap.y) - 0.85) - (0.02 + rib);
    
    return min(min(gates, monoliths), min(trusses, border));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    // 2.5D SDF Surface evaluation
    float d = sceneSDF(uv, t, beat);
    
    // Strict empty center space for clean logo/visual backdrop
    float centerMask = smoothstep(0.18, 0.35, length(uv));
    
    // 2.5D Normal estimation
    vec2 e = vec2(0.005, 0.0);
    vec3 normal = normalize(vec3(
        sceneSDF(uv + e.xy, t, beat) - sceneSDF(uv - e.xy, t, beat),
        sceneSDF(uv + e.yx, t, beat) - sceneSDF(uv - e.yx, t, beat),
        0.035
    ));
    
    // Orbiting 3D point light with audio wobble
    vec3 lightPos = vec3(cos(t * 1.5) * 0.8, sin(t * 1.2) * 0.6, 0.45 + 0.1 * audioMed);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(lightDir + viewDir);
    
    // Brushed-metal lighting components
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(normal, halfVec), 0.0), 24.0) * specularGlow;
    float rim = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0) * 1.8;
    
    // Dynamic accent color rotation & audio flash
    vec3 accent = laserColor.rgb;
    if (hueShift > 0.001) {
        accent = hsv2rgb(vec3(fract(hueShift + t * 0.05), 0.9, 1.0));
    }
    
    // Composite Gunmetal & Neon Laser aesthetic
    float surface = smoothstep(0.015, -0.015, d);
    float edgePulse = smoothstep(0.03, 0.0, abs(d)) * (1.2 + audioHigh * 1.5);
    
    vec3 metalCol = metalTone.rgb * (diff * 0.8 + 0.15) + vec3(spec * 1.2);
    vec3 finalCol = mix(vec3(0.0), metalCol, surface);
    
    // Sharp neon rim & laser outlines
    finalCol += edgePulse * accent * 1.4;
    finalCol += rim * accent * surface * 0.7;
    
    // Central framing safety & overall intensity clamp
    finalCol *= centerMask;
    finalCol = clamp(finalCol, 0.0, 1.0);
    
    // Layer 3 Add/Screen overlay alpha rule
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}