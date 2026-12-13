/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.15, "MAX": 0.6 },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.85, 0.9, 0.95, 1.0] },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "specularPwr", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
float sdGear(vec2 p, float r, float teeth, float toothH) {
    float a = atan(p.y, p.x);
    float d = length(p);
    float modTeeth = cos(a * teeth) * toothH;
    return d - (r + modTeeth);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec3 lightDir = normalize(vec3(cos(t * 1.5), sin(t * 1.5), 0.8));
    vec3 col = vec3(0.0);
    
    // Outer Gear (Counter-clockwise)
    float cr1 = cos(t * 0.5); float sr1 = sin(t * 0.5);
    vec2 gUV1 = mat2(cr1, -sr1, sr1, cr1) * uv;
    float dGear1 = abs(sdGear(gUV1, 0.7, gearTeeth, 0.035)) - 0.04;
    
    // Inner Gear (Clockwise)
    float cr2 = cos(-t * 0.7); float sr2 = sin(-t * 0.7);
    vec2 gUV2 = mat2(cr2, -sr2, sr2, cr2) * uv;
    float dGear2 = abs(sdGear(gUV2, 0.52, gearTeeth * 0.75, 0.03)) - 0.03;
    
    float gearUnion = min(dGear1, dGear2);
    
    if (gearUnion < 0.0) {
        vec2 n2d = normalize(vec2(dFdx(gearUnion), dFdy(gearUnion)) + 0.0001);
        vec3 norm = normalize(vec3(n2d, 0.5));
        float diff = clamp(dot(norm, lightDir), 0.0, 1.0);
        float spec = pow(clamp(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0, 1.0), specularPwr);
        col += metalColor.rgb * (diff * 0.6 + 0.2) + vec3(spec * 0.8);
    }
    
    // Plasma Reactor Core
    float r = length(uv);
    float pulse = 1.0 + 0.4 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + 0.3 * audioBass;
    float ringD = abs(r - coreRadius * pulse);
    col += plasmaColor.rgb * (0.012 / (ringD + 0.008)) * (1.0 + 0.5 * audioHigh);
    
    float coreInner = smoothstep(coreRadius * 0.85, 0.0, r);
    col += plasmaColor.rgb * coreInner * 0.7 * pulse;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
