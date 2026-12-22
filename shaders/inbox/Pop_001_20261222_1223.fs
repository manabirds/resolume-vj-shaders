/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Candy Pop Hearts and Stars",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 28.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0) {
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
    }
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                    dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
    const vec2 k1 = vec2(0.809016994375, -0.587785252292);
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
    uv /= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    
    // Center Plump Heart
    vec2 hp = uv - vec2(0.0, -0.15 + tCirc.y * 0.05);
    hp.y += 0.2;
    hp *= 2.8;
    float dH = sdHeart(vec2(hp.x, -hp.y));
    if (dH < 0.0) {
        vec3 norm = normalize(vec3(dFdx(dH), dFdy(dH), 0.08));
        vec3 lDir = normalize(vec3(-0.4, 0.6, 0.7));
        float spec = pow(max(dot(norm, lDir), 0.0), glossiness);
        vec3 base = vec3(1.0, 0.2, 0.5);
        col = base * (0.6 + 0.4 * norm.z) + vec3(1.0) * spec;
    } else {
        col += vec3(1.0, 0.3, 0.6) * (0.015 / (dH + 0.02));
    }
    
    // Floating Candy Stars
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float ang = fi * 1.570796 + t;
        vec2 sp = uv - vec2(cos(ang), sin(ang)) * 0.55;
        float dS = sdStar5(sp * 4.0, 0.4, 0.5);
        if (dS < 0.0) {
            vec3 starColor = vec3(0.5 + 0.5 * cos(fi + hueShift * 6.28 + vec3(0.0, 1.5, 3.0)));
            col += starColor * 1.2;
        } else {
            col += vec3(1.0, 0.9, 0.4) * (0.008 / (dS + 0.03));
        }
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
