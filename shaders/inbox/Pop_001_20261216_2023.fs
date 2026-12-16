/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy candy hearts and sparkling stars cute pop overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "glossySpec", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] }
  ]
}*/
float heartSDF(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0) {
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.353553;
    }
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float star4(vec2 p, float s) {
    p = abs(p);
    return (p.x + p.y) - s;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    
    // Bouncing heart animation
    float bounce = sin(t * 3.0) * 0.06 + (audioBass * 0.08);
    vec2 pHeart = (uv - vec2(0.0, bounce + 0.05)) / heartSize;
    pHeart.y = -pHeart.y; // Correct orientation
    
    float hD = heartSDF(pHeart * 1.8);
    
    // 2.5D normal on heart surface
    vec2 eps = vec2(0.005, 0.0);
    float nx = (heartSDF((pHeart + eps.xy) * 1.8) - heartSDF((pHeart - eps.xy) * 1.8)) / (2.0 * eps.x);
    float ny = (heartSDF((pHeart + eps.yx) * 1.8) - heartSDF((pHeart - eps.yx) * 1.8)) / (2.0 * eps.x);
    vec3 normal = normalize(vec3(-nx, -ny, 0.45));
    
    vec3 lightDir = normalize(vec3(0.4, 0.7, 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), glossySpec);
    
    float heartMask = smoothstep(0.02, 0.0, hD);
    vec3 heartCol = (candyColor.rgb * (0.6 + 0.6 * diff) + vec3(spec * 1.3)) * heartMask;
    
    // Orbiting 4-point diamond sparkles
    vec3 sparkles = vec3(0.0);
    for(int i = 0; i < 4; i++) {
        float ang = float(i) * 1.5707963 + t * 1.5;
        vec2 sPos = vec2(cos(ang), sin(ang)) * (heartSize * 1.6);
        float sd = star4(uv - sPos, 0.04 * (1.0 + audioHigh * 0.5));
        sparkles += vec3(0.006 / (abs(sd) + 0.008)) * vec3(1.0, 0.9, 0.4);
    }
    
    vec3 col = heartCol + sparkles * sparkleGlow;
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
