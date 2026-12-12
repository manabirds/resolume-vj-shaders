/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.7, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
    p.y -= 0.1;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0) {
        return sqrt(pow(x - 0.25, 2.0) + pow(y - 0.75, 2.0)) - 0.35;
    }
    return sqrt(min(pow(x - 0.0, 2.0) + pow(y - 1.0, 2.0), pow(x - 0.5, 2.0) + pow(y - 0.0, 2.0))) - 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = 0.5 + 0.5 * cos(phase * 6.2831853);
    float bassBoost = 1.0 + audioBass * 0.5;

    vec3 col = vec3(0.05, 0.02, 0.1);
    vec2 p = uv;
    float dHeart = sdHeart(p * (2.0 + beat * 0.2));
    
    vec3 baseCol = primaryColor.rgb;
    baseCol = hsv2rgb(mod(vec3(0.8 + hueShift + sin(t)*0.1, 0.8, 1.0), 1.0));
    
    float glow = smoothstep(0.4, 0.0, abs(dHeart)) * glowIntensity * bassBoost;
    vec3 heartCol = mix(baseCol, vec3(1.0, 0.9, 0.9), smoothstep(0.0, -0.2, dHeart));
    col += heartCol * glow;

    for(float i=1.0; i<=6.0; i++) {
        float fi = i * 1.5;
        vec2 bp = uv + vec2(sin(t * 0.5 + fi) * 0.6, cos(t * 0.3 + fi * 1.2) * 0.5);
        float dist = length(bp);
        float bsz = 0.1 + 0.05 * sin(fi + t);
        float bokeh = smoothstep(bsz, bsz - 0.05, dist);
        vec3 bcol = hsv2rgb(vec3(fract(hueShift + fi * 0.2 + t * 0.05), 0.7, 1.0));
        col += bcol * bokeh * 0.6 * glowIntensity;
    }

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
