/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Industrial Brutalist Gates [Layer4]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioKick", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5) * audioKick;

    float open = (sin(t) * 0.2 + 0.3) * gateOpening * (1.0 + kick * 0.4);
    vec2 pLeft = uv - vec2(-0.4 - open, 0.0);
    vec2 pRight = uv - vec2(0.4 + open, 0.0);

    float dL = sdBox(pLeft, vec2(0.35, 0.7));
    float dR = sdBox(pRight, vec2(0.35, 0.7));
    float gateDist = min(dL, dR);

    vec2 eps = vec2(0.002, 0.0);
    float dLx = sdBox(pLeft + eps.xy, vec2(0.35, 0.7)) - sdBox(pLeft - eps.xy, vec2(0.35, 0.7));
    float dLy = sdBox(pLeft + eps.yx, vec2(0.35, 0.7)) - sdBox(pLeft - eps.yx, vec2(0.35, 0.7));
    float dRx = sdBox(pRight + eps.xy, vec2(0.35, 0.7)) - sdBox(pRight - eps.xy, vec2(0.35, 0.7));
    float dRy = sdBox(pRight + eps.yx, vec2(0.35, 0.7)) - sdBox(pRight - eps.yx, vec2(0.35, 0.7));
    vec2 g = dL < dR ? vec2(dLx, dLy) : vec2(dRx, dRy);
    vec3 norm = normalize(vec3(g * 20.0, 0.6));

    vec3 lightPos = vec3(sin(t * 1.5) * 0.8, cos(t * 1.5) * 0.6, 0.8);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    float diff = max(dot(norm, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 16.0 / metalRoughness);

    vec3 gunmetal = vec3(0.2, 0.22, 0.25) * diff + vec3(0.8) * spec * 0.5;
    float gateMask = smoothstep(0.005, -0.005, gateDist);
    vec3 col = gunmetal * gateMask;

    float laser = abs(uv.x);
    vec3 laserCol = vec3(0.0, 0.9, 1.0);
    if (hueShift > 0.5) laserCol = vec3(1.0, 0.1, 0.2);
    col += laserCol * (laserGlow * 0.02 / (laser + 0.015)) * (1.0 + kick * 2.0);
    col += vec3(0.8) * exp(-abs(gateDist) * 80.0) * laserGlow * 0.4;

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
