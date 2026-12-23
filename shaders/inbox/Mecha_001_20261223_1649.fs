/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Reactor Core with counter-rotating gears",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "plasmaPower", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float gearSDF(vec2 p, float r, float teeth, float toothH) {
    float angle = atan(p.y, p.x);
    float dCirc = length(p) - r;
    float wave = cos(angle * teeth) * toothH;
    return dCirc - wave;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * 0.78539816;
    float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    
    vec2 pGear1 = rot2D(loopT) * uv;
    vec2 pGear2 = rot2D(-loopT * 0.75) * uv;
    
    float g1 = gearSDF(pGear1, 0.52, gearTeeth, 0.025);
    float g1Hole = abs(length(uv) - 0.52) - 0.06;
    float g1Final = max(g1, -g1Hole);
    
    float g2 = gearSDF(pGear2, 0.34, gearTeeth * 0.75, 0.02);
    float g2Hole = abs(length(uv) - 0.34) - 0.04;
    float g2Final = max(g2, -g2Hole);
    
    float rCenter = length(uv);
    float ring1 = abs(rCenter - 0.2) - 0.008;
    float ring2 = abs(rCenter - 0.12) - 0.005;
    
    vec3 lightPos = vec3(cos(lightAngle * 6.28 + loopT) * 0.6, sin(lightAngle * 6.28 + loopT) * 0.6, 0.5);
    vec3 N = normalize(vec3(uv * 0.8, 0.4));
    vec3 L = normalize(lightPos - vec3(uv, 0.0));
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, normalize(L + vec3(0.0, 0.0, 1.0))), 0.0), 28.0);
    
    vec3 metal = (vec3(0.18, 0.2, 0.24) * diff + vec3(0.9) * spec);
    
    float aa = fwidth(rCenter);
    float mG1 = smoothstep(aa, -aa, g1Final);
    float mG2 = smoothstep(aa, -aa, g2Final);
    
    float plasmaCore = exp(-rCenter * 14.0) * plasmaPower * (1.5 + kick * 2.0);
    float plasmaRing = exp(-abs(ring1) * 60.0) + exp(-abs(ring2) * 80.0);
    
    vec3 col = metal * (mG1 + mG2);
    col += coreColor.rgb * (plasmaRing * 1.2 + plasmaCore * 2.0);
    
    float sweep = step(0.98, cos(atan(uv.y, uv.x) - loopT * 2.0));
    col += vec3(1.0, 0.3, 0.2) * sweep * step(0.1, rCenter) * step(rCenter, 0.6);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
