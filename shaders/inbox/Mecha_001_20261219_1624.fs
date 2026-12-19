/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Tech Sci-Fi Mecha Reactor Core",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uTeethCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uReactorEnergy", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uMetallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { return mat2(cos(a), -sin(a), sin(a), cos(a)); }

float sdGear(vec2 p, float r1, float r2, float teeth, float tRot) {
    p = rot(tRot) * p;
    float angle = atan(p.y, p.x);
    float toothMod = sin(angle * teeth) * 0.04;
    float d = abs(length(p) - (r1 + toothMod)) - (r2 - r1);
    return d;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);

    float dCore = length(uv) - (0.2 + bass * 0.05);
    float coreGlow = 0.03 / (abs(dCore) + 0.02) * uReactorEnergy;
    
    float g1 = sdGear(uv, 0.32, 0.36, uTeethCount, t);
    float g2 = sdGear(uv, 0.44, 0.47, uTeethCount * 1.5, -t * 0.8);
    float ringSDF = min(g1, g2);

    vec2 eps = vec2(0.003, 0.0);
    vec3 n = normalize(vec3(
        (min(sdGear(uv + eps.xy, 0.32, 0.36, uTeethCount, t), sdGear(uv + eps.xy, 0.44, 0.47, uTeethCount * 1.5, -t * 0.8)) - ringSDF) / eps.x,
        (min(sdGear(uv + eps.yx, 0.32, 0.36, uTeethCount, t), sdGear(uv + eps.yx, 0.44, 0.47, uTeethCount * 1.5, -t * 0.8)) - ringSDF) / eps.x,
        0.18
    ));
    
    vec3 lightPos = vec3(cos(t * 2.0) * 0.6, sin(t * 2.0) * 0.6, 0.7);
    vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 20.0) * uMetallic;

    float gearMask = smoothstep(0.015, 0.0, ringSDF);
    vec3 gearColor = (vec3(0.18, 0.22, 0.26) + vec3(0.15) * diff + vec3(spec * 1.2)) * gearMask;

    vec3 coreColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.6), sin(t + hueShift * 6.28318) * 0.5 + 0.5);
    vec3 col = gearColor + coreColor * coreGlow;
    col += coreColor * (0.02 / (abs(length(uv) - 0.41) + 0.01)) * 0.4;

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
