/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "shapeScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.7, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if(p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.3535; stroke:
    return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                    dot(p - 0.5 * vec2(p.x + p.y, p.x + p.y), p - 0.5 * vec2(p.x + p.y, p.x + p.y)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, float rf) {
    const vec2 k1 = vec2(0.80901699437, -0.58778525229);
    const vec2 k2 = vec2(-0.80901699437, 0.58778525229);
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
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 lVec = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 0.5);
    
    vec3 finalCol = vec3(0.0);
    vec2 st = uv * density;
    vec2 id = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float rnd = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    vec2 offset = vec2(sin(t + rnd * 6.28), cos(t * 0.7 + rnd * 6.28)) * 0.25;
    vec2 p = (gv - offset) / (shapeScale * (0.8 + 0.3 * sin(t + rnd * 3.0) + beat * 0.2));
    
    float d = 1.0;
    if (rnd < 0.33) {
        d = sdHeart(p * 2.2 + vec2(0.0, 0.3));
    } else if (rnd < 0.66) {
        d = sdStar(p * 2.5, 0.4, 0.2);
    } else {
        d = length(p) - 0.3;
    }
    
    if (d < 0.0) {
        float normalZ = sqrt(max(0.0, 1.0 - d * d * 16.0));
        vec3 N = normalize(vec3(-p * 4.0, normalZ));
        vec3 L = normalize(vec3(lVec.x, lVec.y, 1.0));
        float spec = pow(max(0.0, dot(reflect(-L, N), vec3(0.0, 0.0, 1.0))), 16.0);
        float rim = 1.0 - max(0.0, N.z);
        
        vec3 shapeColor = hsv2rgb(vec3(hueShift + rnd * 0.6 + lVec.x * 0.1, 0.75, 1.0)) * primaryColor.rgb;
        finalCol = shapeColor * (0.6 + 0.4 * max(0.0, dot(N, L))) + vec3(1.0) * spec * 0.8 + shapeColor * rim * 0.5;
        finalCol *= smoothstep(0.05, 0.0, d);
    }
    
    float spark = 0.01 / (length(p) + 0.001);
    finalCol += vec3(spark * 0.2) * hsv2rgb(vec3(hueShift + 0.5, 0.5, 1.0));
    finalCol *= glowIntensity;
    
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), alpha);
}
