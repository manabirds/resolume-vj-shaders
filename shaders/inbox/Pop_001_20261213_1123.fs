/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "itemScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "bubbleDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.8, 0.1, 1.0] },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
    return sqrt(max(dot(p - vec2(0.0, 1.00), p - vec2(0.0, 1.00)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
    const vec2 k1 = vec2(0.809016994375, -0.587785252292);
    const vec2 k2 = vec2(-k1.x, k1.y);
    p.x = abs(p.x);
    p -= 2.0 * max(dot(k1, p), 0.0) * k1;
    p -= 2.0 * max(dot(k2, p), 0.0) * k2;
    p.x = abs(p.x);
    p.y -= r;
    vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, r);
    float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
    return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    
    vec2 lightDir = normalize(vec2(cos(t * 0.5), sin(t * 0.5) + 0.5));
    
    // Central bouncing glossy heart
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + 0.15 * audioBass);
    vec2 hUV = uv / (itemScale * (1.0 + beat)) + vec2(0.0, 0.15);
    float dH = sdHeart(hUV * 2.8);
    if (dH < 0.0) {
        vec2 norm = normalize(vec2(dFdx(dH), dFdy(dH)) + 0.0001);
        float diff = clamp(dot(norm, lightDir), 0.0, 1.0);
        float spec = pow(clamp(dot(norm, lightDir), 0.0, 1.0), 16.0) * specularGlow;
        float rim = pow(1.0 + dH * 2.0, 3.0);
        vec3 heartCol = mix(primaryColor.rgb, vec3(1.0, 0.7, 0.85), diff * 0.6);
        col += heartCol + vec3(spec + rim * 0.4);
    } else {
        col += primaryColor.rgb * (0.015 / (dH + 0.015)) * 0.5;
    }
    
    // Twinkling background candy stars
    for (float i = 0.0; i < 6.0; i++) {
        float ang = i * 1.047197 + t * 0.3;
        float dist = 0.45 + 0.1 * sin(t + i);
        vec2 starPos = vec2(cos(ang), sin(ang)) * dist;
        vec2 sUV = (uv - starPos) * 3.5;
        float cr = cos(-t * 2.0 + i); float sr = sin(-t * 2.0 + i);
        sUV = mat2(cr, -sr, sr, cr) * sUV;
        float dS = sdStar5(sUV, 0.25, 0.45);
        if (dS < 0.0) {
            col += secondaryColor.rgb * (1.0 + 0.5 * audioHigh);
        } else {
            col += secondaryColor.rgb * (0.005 / (dS + 0.008));
        }
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
