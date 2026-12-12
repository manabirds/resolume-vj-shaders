/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Glossy Candy Hearts & Sparkles",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 80.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float heartSDF(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
    return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sparkle4(vec2 p) {
    p = abs(p);
    float d = p.x + p.y - 0.12;
    return clamp(0.006 / (max(d, 0.001) + 0.006), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass) * pulse;

    vec2 hp = uv / (heartScale * (0.9 + beat * 0.25));
    hp.y += 0.22 - sin(t) * 0.06;

    float dH = heartSDF(hp * 2.2);
    vec3 col = vec3(0.0);

    if (dH < 0.0) {
        vec2 eps = vec2(0.008, 0.0);
        float nx = (heartSDF((hp + eps.xy) * 2.2) - heartSDF((hp - eps.xy) * 2.2)) / (2.0 * eps.x);
        float ny = (heartSDF((hp + eps.yx) * 2.2) - heartSDF((hp - eps.yx) * 2.2)) / (2.0 * eps.x);
        vec3 normal = normalize(vec3(nx, ny, 0.5));

        vec3 lightPos = vec3(cos(t) * 0.8, 0.8, 0.7);
        vec3 lightDir = normalize(lightPos - vec3(hp, 0.0));
        float diff = max(dot(normal, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), specularPower);
        float rim = pow(1.0 - max(dot(normal, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);

        vec3 candyTint = heartColor.rgb + 0.2 * sin(vec3(0.0, 1.5, 3.0) + hueShift * 6.28);
        col = candyTint * (0.55 + 0.45 * diff) + vec3(1.0) * spec * 0.95 + candyTint * rim * 0.6;
    }

    float edgeGlow = (0.01 / (abs(dH) + 0.02)) * 0.4;
    col += heartColor.rgb * edgeGlow;

    for (float i = 0.0; i < 8.0; i += 1.0) {
        float ang = i * (6.2831853 / 8.0) + t * 0.6;
        float rad = 0.55 + 0.15 * sin(t * 2.0 + i);
        vec2 spPos = vec2(cos(ang), sin(ang)) * rad;
        float sp = sparkle4(uv - spPos);
        col += vec3(1.0, 0.9, 0.5) * sp * (0.8 + 0.4 * sin(t * 3.0 + i));
    }

    float bgR = length(uv);
    vec3 bgGrad = vec3(0.06, 0.02, 0.08) * (1.0 - bgR * 0.5);
    col = max(col, bgGrad);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
