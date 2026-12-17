/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.2, 1.0] }
  ]
}*/
float heartSDF(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
    return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float star4SDF(vec2 p, float s) {
    p = abs(p);
    return (p.x + p.y - s) * 0.7071;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    // Central Plump Candy Heart
    float bounce = abs(sin(t * 2.0)) * 0.08 + beat * 0.06;
    vec2 pHeart = (uv - vec2(0.0, bounce + 0.05)) / (heartScale * (1.0 + beat * 0.15));
    pHeart.y = -pHeart.y + 0.45;
    
    float dH = heartSDF(pHeart);
    
    // 2.5D Glossy Candy Normal & Specular Lighting
    vec2 eps = vec2(0.005, 0.0);
    vec2 nH = normalize(vec2(
        heartSDF(pHeart + eps.xy) - heartSDF(pHeart - eps.xy),
        heartSDF(pHeart + eps.yx) - heartSDF(pHeart - eps.yx)
    ));
    
    vec3 lightDir = normalize(vec3(0.5, 0.8, 0.7));
    float diffH = max(dot(vec3(nH, 0.5), lightDir), 0.0);
    float specH = pow(max(dot(reflect(-lightDir, vec3(nH, 0.5)), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * glossIntensity;
    
    vec3 hCol = candyColor.rgb * (0.6 + 0.5 * diffH) + vec3(specH * 1.2);
    float heartMask = smoothstep(0.01, -0.01, dH);
    float heartRim = exp(-abs(dH) * 20.0) * 0.5;
    
    vec3 col = (hCol + heartRim * vec3(1.0, 0.8, 0.9)) * heartMask;
    
    // Orbiting 4-Point Sparkling Diamond Stars
    for (float i = 0.0; i < 6.0; i++) {
        if (i >= sparkleCount) break;
        float ang = i * (6.2831853 / sparkleCount) + t * 0.7;
        float rad = 0.48 + 0.08 * sin(t * 3.0 + i);
        vec2 pStar = uv - vec2(cos(ang), sin(ang)) * rad;
        float dS = star4SDF(pStar, 0.045 + 0.015 * sin(t * 4.0 + i * 2.0));
        float starGlow = exp(-abs(dS) * 35.0);
        col += starColor.rgb * starGlow * (0.8 + 0.4 * beat);
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
