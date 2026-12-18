/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCoreRadius", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "uGearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 6.28318 },
    { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float mapGear(vec2 p, float r, float teeth, float t) {
    float angle = atan(p.y, p.x) + t;
    float d = length(p) - r;
    float tooth = sin(angle * teeth) * 0.025;
    return d - tooth;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);

    float g1 = abs(mapGear(uv, uCoreRadius * 1.1, uGearTeeth, t)) - 0.015;
    float g2 = abs(mapGear(uv, uCoreRadius * 0.75, uGearTeeth * 0.75, -t * 1.4)) - 0.012;
    float rings = abs(length(uv) - uCoreRadius * 0.4) - 0.008;

    vec2 eps = vec2(0.002, 0.0);
    float dBase = min(min(g1, g2), rings);
    float dx = (min(min(abs(mapGear(uv + eps.xy, uCoreRadius * 1.1, uGearTeeth, t)) - 0.015,
                        abs(mapGear(uv + eps.xy, uCoreRadius * 0.75, uGearTeeth * 0.75, -t * 1.4)) - 0.012),
                    abs(length(uv + eps.xy) - uCoreRadius * 0.4) - 0.008) - dBase) / eps.x;
    float dy = (min(min(abs(mapGear(uv + eps.yx, uCoreRadius * 1.1, uGearTeeth, t)) - 0.015,
                        abs(mapGear(uv + eps.yx, uCoreRadius * 0.75, uGearTeeth * 0.75, -t * 1.4)) - 0.012),
                    abs(length(uv + eps.yx) - uCoreRadius * 0.4) - 0.008) - dBase) / eps.x;
    vec3 norm = normalize(vec3(-dx, -dy, 0.35));

    vec3 lightDir = normalize(vec3(cos(uLightAngle + t), sin(uLightAngle + t), 0.8));
    float diff = max(dot(norm, lightDir), 0.0);
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfV = normalize(lightDir + viewDir);
    float spec = pow(max(dot(norm, halfV), 0.0), 24.0);

    float gearIso = smoothstep(0.005, 0.0, dBase);
    float glow = exp(-max(dBase, 0.0) * 22.0) * (0.6 + audio * 1.2);

    vec3 metalCol = vec3(0.6, 0.8, 1.0) * diff + vec3(1.0) * spec;
    vec3 neonCol = vec3(0.0, 0.9, 1.0) * glow * 1.5 + vec3(1.0, 0.3, 0.1) * exp(-length(uv) * 6.0) * (0.8 + audio * 2.0);
    vec3 col = metalCol * gearIso + neonCol;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
