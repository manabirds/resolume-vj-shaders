/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Pop Festival Glossy Candy Hearts & 3D Sparkles Layer 4 Main Visual Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uGlossiness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uPopColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.65, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
    return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                    dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r) {
    p = abs(p);
    float d = (p.x + p.y) - r;
    return d * 0.7071;
}

vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(t), sin(t));

    vec3 bg = mix(vec3(0.06, 0.01, 0.08), vec3(0.02, 0.04, 0.12), uv.y + 0.5);

    float pulse = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.2;
    vec2 heartUV = uv * uScale + vec2(0.0, 0.25);
    heartUV += vec2(tCirc.x * 0.1, tCirc.y * 0.08);
    float dH = sdHeart(heartUV) - pulse;

    float dH_dx = sdHeart(heartUV + vec2(0.005, 0.0)) - sdHeart(heartUV - vec2(0.005, 0.0));
    float dH_dy = sdHeart(heartUV + vec2(0.0, 0.005)) - sdHeart(heartUV - vec2(0.0, 0.005));
    vec3 N = normalize(vec3(dH_dx, dH_dy, 0.15));
    vec3 L = normalize(vec3(0.5, 0.8, 1.0));
    float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * uGlossiness;
    float rim = pow(1.0 - max(N.z, 0.0), 3.0);

    float maskHeart = smoothstep(0.01, -0.01, dH);
    vec3 heartCol = uPopColor.rgb + spec * vec3(1.0) + rim * vec3(0.4, 0.8, 1.0);
    float heartGlow = (0.02) / (abs(dH) + 0.03) * uGlowIntensity;

    vec2 starUV = (uv - vec2(0.35 * tCirc.y, 0.3 * tCirc.x)) * 7.0;
    float dS = sdStar(starUV, 0.4);
    float starGlow = (0.015) / (abs(dS) + 0.02);
    vec3 starCol = vec3(1.0, 0.9, 0.4) * starGlow;

    vec3 col = bg + heartCol * maskHeart + uPopColor.rgb * heartGlow + starCol;
    col = hueRotate(col, uHueShift);

    gl_FragColor = vec4(col, 1.0);
}
