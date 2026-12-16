/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "shapeScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] } ] }*/
float sdHeart(vec2 p) {
    p.y -= 0.1;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0)
        return sqrt(dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5))) - sqrt(2.0) / 4.0;
    return sqrt(min(dot(p - vec2(-0.25, 0.75), p - vec2(-0.25, 0.75)), dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)))) * ((p.x < 0.0) ? -1.0 : 1.0);
}

float sdStar5(vec2 p, float r, float rf) {
    const vec2 k1 = vec2(0.809016994375, -0.587785252292);
    const vec2 k2 = vec2(-0.309016994375, -0.951056516295);
    p.x = abs(p.x);
    p -= 2.0 * max(dot(k1, p), 0.0) * k1;
    p -= 2.0 * max(dot(k2, p), 0.0) * k2;
    p.x = abs(p.x);
    p.y -= r;
    vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0, 1);
    float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
    return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float audioPulse = 1.0 + audioHigh * 0.4;
    
    vec2 p = uv * shapeScale;
    p.y += sin(t + p.x * 2.0) * 0.08;
    
    vec2 heartP = p * mat2(cos(t * 0.5), -sin(t * 0.5), sin(t * 0.5), cos(t * 0.5));
    float dHeart = sdHeart(heartP * 1.5);
    float heartShape = smoothstep(0.02, 0.005, abs(dHeart) - 0.02) * 1.5 + smoothstep(0.0, -0.05, dHeart);
    
    vec2 starP = (uv + vec2(sin(t), cos(t)) * 0.3) * 2.0;
    float dStar = sdStar5(starP, 0.2, 0.5);
    float starShape = smoothstep(0.015, 0.0, abs(dStar));
    
    vec3 colCore = primaryColor.rgb;
    vec3 colHeart = colCore * heartShape * (1.0 - dHeart * 0.5);
    vec3 colStar = vec3(1.0, 0.9, 0.2) * starShape * audioPulse * 2.0;
    
    vec3 finalCol = (colHeart + colStar) * glowIntensity;
    
    float baseHue = mod(hueShift + TIME * 0.05, 1.0);
    finalCol = mix(finalCol, hsv2rgb(vec3(baseHue + length(uv), 0.9, 1.0)) * length(finalCol), hueShift);
    
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}
