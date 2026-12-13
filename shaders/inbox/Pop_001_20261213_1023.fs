/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "bubbleDensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 32.0, "MIN": 10.0, "MAX": 64.0 },
    { "NAME": "starSparkle", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "popPink", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.65, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0) {
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
    }
    return sqrt(min(dot(p - vec2(0.0, 1.00), p - vec2(0.0, 1.00)),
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
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float bounce = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + audioBass * 0.4);

    vec2 heartUV = (uv - vec2(0.0, -0.05 + sin(t) * 0.08)) / (0.65 + bounce * 0.25);
    heartUV.y = -heartUV.y + 0.35;
    float dH = sdHeart(heartUV);

    vec2 eps = vec2(0.008, 0.0);
    vec3 normH = normalize(vec3(sdHeart(heartUV + eps.xy) - dH, sdHeart(heartUV + eps.yx) - dH, 0.18));
    vec3 lightPos = normalize(vec3(cos(t), sin(t) * 0.5 + 0.5, 0.85));
    float specH = pow(max(dot(reflect(-vec3(0.0, 0.0, 1.0), normH), lightPos), 0.0), candyGloss);
    float rimH = pow(1.0 - abs(normH.z), 2.5);

    vec3 heartColor = mix(popPink.rgb, vec3(1.0, 0.7, 0.2), 0.3 + 0.3 * sin(t));
    heartColor = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 1.8, 3.6) + dH * 2.0);
    vec3 col = vec3(0.0);

    if (dH < 0.0) {
        col = heartColor + specH * 1.8 + rimH * vec3(1.0, 0.9, 1.0) * 0.9;
    }
    float edgeGlow = smoothstep(0.08, 0.0, abs(dH));
    col += edgeGlow * heartColor * 0.8;

    // 4 Corner Stars
    for (int i = 0; i < 4; i++) {
        float ang = float(i) * 1.5707963 + 0.785398;
        vec2 starPos = vec2(cos(ang), sin(ang)) * (0.75 + 0.05 * sin(t * 2.0 + float(i)));
        vec2 sUV = uv - starPos;
        float sRot = t * (i % 2 == 0 ? 1.0 : -1.0);
        sUV = mat2(cos(sRot), -sin(sRot), sin(sRot), cos(sRot)) * sUV;
        float dS = sdStar5(sUV, 0.15, 0.45);
        float starGlow = smoothstep(0.04, 0.0, dS) * starSparkle;
        col += starGlow * vec3(1.0, 0.92, 0.4) * (1.2 + audioHigh);
    }

    // Bokeh Bubbles
    vec2 bUV = uv * bubbleDensity * 3.0;
    float bubble = smoothstep(0.35, 0.0, length(fract(bUV + vec2(0.0, loopProgress * 2.0)) - 0.5));
    col += bubble * vec3(0.4, 0.8, 1.0) * 0.3;

    col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
