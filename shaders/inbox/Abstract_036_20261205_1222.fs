/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.8, "MAX": 4.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "centerClear", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 1.6 }
  ]
}*/

vec3 palette(float t, float shift) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.05, 0.33, 0.67) + shift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5;
    
    // Polar coords for gentle central swirl
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    angle += twist * sin(r * 3.0 - t * 0.8) * 0.5;
    vec2 p = vec2(cos(angle), sin(angle)) * r * zoom;

    // Multi-tier domain warping for iridescent ribbons
    vec2 q = vec2(0.0);
    q.x = sin(p.x * 2.1 + t + cos(p.y * 1.5 + t * 0.6));
    q.y = cos(p.y * 2.3 - t * 0.7 + sin(p.x * 1.8 - t * 0.4));

    vec2 r_warp = vec2(0.0);
    r_warp.x = sin(p.x + warpStrength * q.x + 1.7 - t * 0.3);
    r_warp.y = cos(p.y + warpStrength * q.y + 2.8 + t * 0.5);

    float ribbon1 = sin(dot(p + r_warp, vec2(1.2, 0.8)) * 3.0 + t);
    float ribbon2 = cos(dot(p - r_warp, vec2(-0.7, 1.4)) * 3.5 - t * 1.2);
    float field = ribbon1 * 0.55 + ribbon2 * 0.45;
    
    // Pseudo-normal & specular highlight for 2.5D liquid finish
    vec2 eps = vec2(0.02, 0.0);
    float f_dx = (sin((p.x + eps.x + r_warp.x) * 3.0) - sin((p.x - eps.x + r_warp.x) * 3.0)) / (2.0 * eps.x);
    float f_dy = (cos((p.y + eps.x + r_warp.y) * 3.0) - cos((p.y - eps.x + r_warp.y) * 3.0)) / (2.0 * eps.x);
    vec3 norm = normalize(vec3(-f_dx * 0.3, -f_dy * 0.3, 1.0));
    vec3 lightDir = normalize(vec3(sin(t * 0.7), cos(t * 0.5), 0.8));
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 12.0) * 0.4;

    // Rich iridescent color mapping
    float colorParam = field * 0.8 + length(q) * 0.5 + t * 0.1;
    vec3 baseCol = palette(colorParam, hueShift);
    
    // Deepen negative space to keep pure dark background valleys
    float mask = smoothstep(-0.35, 0.75, field);
    vec3 col = baseCol * mask * glowIntensity + spec * mask;

    // Keep central area calm for foreground logos / text (centerClear)
    float centerFade = smoothstep(0.05, 0.65 + centerClear * 0.5, r);
    col = mix(col * 0.3, col, centerFade);

    // Saturation and soft highlight compression
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col = mix(vec3(luma), col, saturation);
    col = col / (1.0 + col * 0.25); // tone-map whiteout guard

    gl_FragColor = vec4(col, 1.0);
}