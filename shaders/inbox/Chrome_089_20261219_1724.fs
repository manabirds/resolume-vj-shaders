/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer2] Futuristic Y2K Liquid Chrome & Mercury Slime Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float heightField(vec2 p, float t) {
    float h = sin(p.x * 2.0 + t) * cos(p.y * 2.0 + t * 0.7);
    h += 0.5 * sin(p.y * 3.0 - t * 0.8 + sin(p.x * 2.5));
    h += 0.25 * cos(length(p) * 4.0 - t * 1.2);
    return h;
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

    vec2 p = uv * complexity;
    float eps = 0.005;
    float hC = heightField(p, loopT);
    float hR = heightField(p + vec2(eps, 0.0), loopT);
    float hU = heightField(p + vec2(0.0, eps), loopT);

    vec3 N = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 0.65));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 R = reflect(-V, N);

    vec3 lightPos = vec3(cos(loopT) * 1.5, sin(loopT) * 1.5, 2.0);
    vec3 L = normalize(lightPos - vec3(uv, 0.0));
    vec3 H = normalize(L + V);

    float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);
    float spec = pow(max(dot(N, H), 0.0), specularPower) * (1.2 + audioBoost * 1.5);

    vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (R.x * 0.5 + R.y * 0.5 + vec3(0.0, 0.33, 0.67)));
    vec3 chrome = mix(vec3(0.08, 0.1, 0.12), vec3(0.9, 0.95, 1.0), spec);
    chrome += rainbow * iridescence * (fresnel + 0.25);

    chrome = rotateHue(chrome, hueShift);
    gl_FragColor = vec4(chrome, 1.0);
}
