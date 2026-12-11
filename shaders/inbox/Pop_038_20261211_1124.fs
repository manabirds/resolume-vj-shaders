/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Joyful Glossy 2.5D Candy Hearts & Twinkling Star Festival",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glossRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "popPalette", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] },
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

float sdStar5(in vec2 p, in float r, in float rf) {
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
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    // Bouncing Plump Heart Center
    vec2 hUV = uv;
    hUV.y += 0.08 + sin(t * 2.0) * 0.04;
    float hScale = heartScale * (1.0 + beat * 0.22);
    vec2 pHeart = (hUV / hScale) + vec2(0.0, 0.35);
    float dH = sdHeart(pHeart);

    // 2.5D Glossy Candy Normal & Light
    vec3 lightPos = vec3(loopCirc.x * 1.5, 1.2, 1.2);
    vec3 surfaceNormal = normalize(vec3(-pHeart.x, -pHeart.y, 0.7));
    vec3 lightDir = normalize(lightPos - vec3(hUV, 0.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(lightDir + viewDir);

    float diff = max(dot(surfaceNormal, lightDir), 0.0);
    float spec = pow(max(dot(surfaceNormal, halfVec), 0.0), 30.0 / glossRoughness);
    float rim = pow(1.0 - max(dot(surfaceNormal, viewDir), 0.0), 2.5);

    float heartMask = 1.0 - smoothstep(0.0, 0.03, dH);
    vec3 heartCol = popPalette.rgb * (diff * 0.65 + 0.45) + vec3(spec * 1.1) + vec3(1.0, 0.7, 0.9) * rim * 0.6;

    // Orbiting 5-Point Twinkling Stars
    float starAcc = 0.0;
    for (float i = 0.0; i < 4.0; i += 1.0) {
        float ang = t + i * 1.5707963;
        vec2 starPos = vec2(cos(ang), sin(ang)) * 0.65;
        vec2 sUV = uv - starPos;
        float sRot = -t * 2.0 + i;
        sUV = mat2(cos(sRot), -sin(sRot), sin(sRot), cos(sRot)) * sUV;
        float dStar = sdStar5(sUV, 0.08, 0.45);
        starAcc += smoothstep(0.015 * sparkleGlow, 0.0, dStar) * (1.2 + 0.6 * sin(t * 4.0 + i));
    }

    // Floating Bokeh Bubbles
    float bokeh = 0.0;
    for (float j = 1.0; j <= 5.0; j += 1.0) {
        vec2 bPos = vec2(sin(t + j * 2.1) * 0.7, cos(t * 0.7 + j * 1.4) * 0.6);
        float bDist = length(uv - bPos);
        bokeh += (0.01 / (bDist * bDist + 0.008)) * 0.025;
    }

    vec3 finalHeart = heartCol * heartMask;
    vec3 finalStars = vec3(1.0, 0.9, 0.3) * starAcc;
    vec3 finalBokeh = vec3(0.4, 0.8, 1.0) * bokeh;

    vec3 col = finalHeart + finalStars + finalBokeh;
    if (hueShift > 0.001) {
        col = fract(col + hueShift);
    }
    col = col / (1.0 + col * 0.3);

    gl_FragColor = vec4(col, 1.0);
}
