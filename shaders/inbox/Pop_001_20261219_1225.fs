/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uBounce", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0) {
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
    }
    return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, float rf) {
    const vec2 k1 = vec2(0.809016994, -0.587785252);
    const vec2 k2 = vec2(-k1.x, k1.y);
    p.x = abs(p.x);
    p -= 2.0 * max(dot(k1, p), 0.0) * k1;
    p -= 2.0 * max(dot(k2, p), 0.0) * k2;
    p.x = abs(p.x);
    p.y -= r;
    vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
    float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
    return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float kick = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    vec2 pHeart = uv - vec2(0.0, sin(t * 2.0) * 0.08 * uBounce);
    float dH = sdHeart(pHeart * 2.8 + vec2(0.0, 0.6));
    
    if (dH < 0.0) {
        vec3 n = normalize(vec3(pHeart * 4.0, sqrt(max(0.0, 0.15 - dH * dH))));
        vec3 ld = normalize(vec3(0.5, 0.7, 1.0));
        float diff = max(dot(n, ld), 0.1);
        float spec = pow(max(dot(reflect(-ld, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
        vec3 candyPink = vec3(1.0, 0.15, 0.55);
        col = candyPink * diff + vec3(1.0, 0.8, 0.9) * spec * 1.5;
    }
    col += vec3(1.0, 0.2, 0.6) * (0.015 / (abs(dH) + 0.015)) * uGlow;

    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float a = t + fi * 1.5707963;
        vec2 pStar = uv - vec2(cos(a) * 0.45, sin(a * 2.0) * 0.25);
        float dS = sdStar(pStar * 5.0, 0.5, 0.45);
        float starGlow = 0.008 / (abs(dS) + 0.01);
        col += vec3(1.0, 0.9, 0.2) * starGlow * (1.0 + kick * 2.0);
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
