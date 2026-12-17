/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome and Mercury Sheen",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float height(vec2 p, vec2 c) {
    vec2 q = p + c;
    float h = sin(q.x * 1.5 + sin(q.y * 1.2)) * cos(q.y * 1.5 + cos(q.x * 1.2));
    q = q * 1.8 + vec2(h, -h) * 0.5;
    h += 0.5 * sin(q.x * 2.2 + q.y * 1.8);
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 loopCirc = vec2(cos(t), sin(t)) * viscosity;

    vec2 p = uv * scale;
    vec2 eps = vec2(0.005, 0.0);
    float hC = height(p, loopCirc);
    float hX = height(p + eps.xy, loopCirc);
    float hY = height(p + eps.yx, loopCirc);

    vec3 normal = normalize(vec3(-(hX - hC) / eps.x, -(hY - hC) / eps.x, 1.0));
    vec3 view = vec3(0.0, 0.0, 1.0);
    vec3 light = normalize(vec3(cos(t), sin(t), 1.2));
    vec3 ref = reflect(-view, normal);

    float diff = max(dot(normal, light), 0.0);
    float spec = pow(max(dot(ref, light), 0.0), 32.0) * specularGlow;
    float fresnel = pow(1.0 - max(dot(normal, view), 0.0), 3.0);

    vec3 rainbow = 0.5 + 0.5 * cos(ref.y * 4.0 + vec3(0.0, 0.33, 0.67) * 6.283);
    vec3 chrome = vec3(0.1, 0.12, 0.15) + vec3(0.85) * spec + rainbow * fresnel * iridescence;

    float liquidMask = smoothstep(-0.2, 0.3, hC);
    vec3 col = chrome * liquidMask;
    col = col / (1.0 + col * 0.3);

    gl_FragColor = vec4(col, 1.0);
}
