/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(17.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p); vec2 f = fract(p);
    vec2 u = f*f*(3.0-2.0*f);
    return mix(mix(hash(i), hash(i+vec2(1.0,0.0)), u.x),
               mix(hash(i+vec2(0.0,1.0)), hash(i+vec2(1.0,1.0)), u.x), u.y);
}

float heightMap(vec2 p, vec2 cT) {
    float h = 0.0;
    h += sin(p.x * 2.0 + cT.x) * cos(p.y * 2.0 + cT.y) * 0.5;
    vec2 q = vec2(noise(p + cT), noise(p - cT));
    h += noise(p * 2.0 + q * viscosity) * 0.5;
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 cT = vec2(cos(t), sin(t));

    vec2 p = uv * scale;
    float h = heightMap(p, cT);

    vec2 eps = vec2(0.015, 0.0);
    float hx = (heightMap(p + eps.xy, cT) - h) / eps.x;
    float hy = (heightMap(p + eps.yx, cT) - h) / eps.x;
    vec3 N = normalize(vec3(-hx, -hy, 1.0));
    vec3 V = vec3(0.0, 0.0, 1.0);

    float ang = lightAngle * 6.2831853;
    vec3 L = normalize(vec3(cos(ang), sin(ang), 0.8));
    vec3 R = reflect(-V, N);

    float fresnel = pow(1.0 - max(0.0, dot(N, V)), 3.0);
    float spec = pow(max(0.0, dot(R, L)), 24.0);

    vec3 env = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + R.y * 4.0 + hueShift * 6.28);
    vec3 chrome = mix(vec3(0.85, 0.88, 0.95), env, iridescence * 0.7);

    vec3 col = chrome * (0.3 + fresnel * 0.7) + vec3(spec * 1.2);
    col *= (0.8 + 0.3 * (audioBass + audioVolume));

    gl_FragColor = vec4(col, 1.0);
}
