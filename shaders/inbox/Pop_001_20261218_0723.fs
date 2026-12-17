/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bubbleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.7, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
    return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                    dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
    const vec2 k1 = vec2(0.809016994375, -0.587785252292);
    const vec2 k2 = vec2(-k1.x, k1.y);
    p.x = abs(p.x);
    p -= 2.0*max(dot(k1,p),0.0)*k1;
    p -= 2.0*max(dot(k2,p),0.0)*k2;
    p.x = abs(p.x);
    p.y -= r;
    vec2 ba = rf*vec2(-k1.y,k1.x) - vec2(0.0,1.0)*r;
    float h = clamp(dot(p,ba)/dot(ba,ba), 0.0, r);
    return length(p-ba*h) * sign(p.y*ba.x-p.x*ba.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    float beat = pow(sin(t * 2.0) * 0.5 + 0.5, 4.0) * (0.15 + audioBass * 0.25);

    vec3 bg = mix(vec3(0.04, 0.02, 0.08), vec3(0.12, 0.04, 0.16), uv.y + 0.5);
    bg += sin(uv.x * 6.0 + t + sin(uv.y * 5.0)) * 0.03;

    vec2 hUv = uv + vec2(sin(t), cos(t * 0.8) * 0.3) * 0.15;
    hUv *= 1.0 - beat;
    float dH = sdHeart(hUv * 3.2 + vec2(0.0, 0.6));
    
    vec3 col = bg;
    if (dH < 0.0) {
        vec2 norm = normalize(hUv);
        float spec = pow(max(0.0, dot(norm, normalize(vec2(-0.5, 0.8)))), 16.0) * candyGloss;
        float rim = pow(clamp(1.0 + dH * 4.0, 0.0, 1.0), 2.0);
        vec3 heartCol = mix(primaryColor.rgb, accentColor.rgb, sin(t + uv.x * 2.0) * 0.5 + 0.5);
        col = heartCol * (0.8 + rim * 0.5) + vec3(spec);
    } else {
        col += primaryColor.rgb * exp(-dH * 14.0) * 0.6;
    }

    vec2 sUv = uv - vec2(cos(t * 1.2) * 0.35, sin(t) * 0.25);
    float ang = t * 1.5;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    float dS = sdStar5(rot * sUv * 4.5, 0.6, 0.45);
    if (dS < 0.0) {
        float spec = pow(max(0.0, 1.0 + dS * 3.0), 8.0) * candyGloss;
        col = mix(col, vec3(1.0, 0.95, 0.4) + spec, 0.9);
    } else {
        col += vec3(1.0, 0.8, 0.2) * exp(-dS * 12.0) * 0.5;
    }

    gl_FragColor = vec4(col, 1.0);
}
