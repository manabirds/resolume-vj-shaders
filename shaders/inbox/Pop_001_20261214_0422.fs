/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "shapeSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
    p.y -= 0.1;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                    dot(p - vec2(-0.5, 0.5), p - vec2(-0.5, 0.5)))) * sign(p.x - p.y);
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

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    vec3 col = vec3(0.0);
    
    vec2 p1 = uv * (3.0 / shapeSize) + vec2(sin(t) * 0.8, cos(t * 0.7) * 0.5);
    float d1 = sdHeart(p1);
    float heartShape = smoothstep(0.04, 0.0, d1);
    
    vec2 p2 = uv * (2.5 / shapeSize) + vec2(cos(t * 0.8) * 0.9, sin(t * 1.2) * 0.6);
    float d2 = sdStar5(p2, 0.5, 0.3);
    float starShape = smoothstep(0.03, 0.0, d2);
    
    vec2 p3 = uv * (4.0 / shapeSize) + vec2(sin(t * 1.3) * 1.2, cos(t * 0.5) * 0.8);
    float d3 = length(p3) - 0.3;
    float circleShape = smoothstep(0.05, 0.0, abs(d3) - 0.05);
    
    vec3 col1 = primaryColor.rgb;
    vec3 col2 = secondaryColor.rgb;
    
    if (hueShift > 0.001) {
        col1 = hsv2rgb(vec3(fract(hueShift), 0.9, 1.0));
        col2 = hsv2rgb(vec3(fract(hueShift + 0.33), 0.9, 1.0));
    }
    
    vec3 finalShapeCol = col1 * heartShape + col2 * starShape + vec3(1.0, 0.9, 0.2) * circleShape;
    
    float gloss = smoothstep(-0.2, 0.2, p1.x - p1.y) * heartShape;
    finalShapeCol += vec3(gloss * 0.6);
    
    float pulse = 1.0 + beat * 0.3 + audioBass * 0.4;
    col += finalShapeCol * pulse * glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
