/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Brutalist industrial metal blast gate with 2.5D lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeSharpness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 6.0, "MAX": 40.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * 0.78539816;
    float cycle = 0.5 + 0.5 * sin(loopT);
    
    float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float slide = (gateOpening * 0.4 + cycle * 0.15 + kick * 0.1);
    
    vec2 uvSym = vec2(abs(uv.x) - slide, uv.y);
    
    float dPlate = boxSDF(uvSym - vec2(0.5, 0.0), vec2(0.45, 0.75));
    
    vec2 pRibs = uvSym;
    float ribIdx = floor(pRibs.y * 10.0);
    pRibs.y = fract(pRibs.y * 10.0) - 0.5;
    float dRib = max(boxSDF(pRibs, vec2(0.42, 0.15)), dPlate);
    
    float dDiag = abs(uvSym.x + uvSym.y * 0.5 - 0.3) - 0.02;
    dPlate = min(dPlate, dDiag);
    
    vec3 lightPos = vec3(cos(loopT * 2.0) * 0.8, sin(loopT * 2.0) * 0.5, 0.6);
    vec3 p3D = vec3(uv, 0.0);
    vec3 L = normalize(lightPos - p3D);
    
    vec2 eps = vec2(0.003, 0.0);
    float nx = (boxSDF(vec2(abs(uv.x + eps.x) - slide, uv.y) - vec2(0.5, 0.0), vec2(0.45, 0.75)) -
                boxSDF(vec2(abs(uv.x - eps.x) - slide, uv.y) - vec2(0.5, 0.0), vec2(0.45, 0.75))) / (2.0 * eps.x);
    float ny = (boxSDF(vec2(abs(uv.x) - slide, uv.y + eps.x) - vec2(0.5, 0.0), vec2(0.45, 0.75)) -
                boxSDF(vec2(abs(uv.x) - slide, uv.y - eps.x) - vec2(0.5, 0.0), vec2(0.45, 0.75))) / (2.0 * eps.x);
    vec3 N = normalize(vec3(nx, ny, 0.35));
    
    float diff = max(dot(N, L), 0.0);
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    float spec = pow(max(dot(N, H), 0.0), 32.0) * specularGlow;
    
    float mask = smoothstep(0.01, 0.0, dPlate);
    float edge = exp(-abs(dPlate) * edgeSharpness);
    
    vec3 metalCol = vec3(0.12, 0.14, 0.16) * diff + vec3(0.8, 0.85, 0.9) * spec;
    vec3 neonCol = accentColor.rgb * edge * (1.5 + kick * 2.0);
    
    vec3 col = (metalCol * mask) + neonCol;
    col *= smoothstep(0.05, 0.18, length(uv));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
