/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float sdHeart(vec2 p) {
    p.y -= 0.1;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                    dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * ((p.x - p.y > 0.0) ? -1.0 : 1.0);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    
    float t = phase * 6.2831853;
    vec2 tOffset = vec2(sin(t), cos(t)) * 0.15 * speed;
    
    vec2 p = uv * uScale + tOffset;
    p *= mat2(cos(t * 0.2), -sin(t * 0.2), sin(t * 0.2), cos(t * 0.2));
    
    // Infinite repeating grid of sweet items
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float d = sdHeart(f * 1.5);
    float pulse = 1.0 + 0.1 * sin(t * 2.0 + id.x + id.y) + uAudioMed * 0.2;
    
    vec3 col = vec3(0.02, 0.01, 0.05);
    
    if (d < 0.2) {
        float rim = smoothstep(0.2, 0.0, d);
        float spec = smoothstep(0.05, -0.1, d + 0.1);
        vec3 itemCol = hsv2rgb(vec3(fract(id.x * 0.15 + id.y * 0.2 + hueShift), 0.7, 0.9));
        col = itemCol * (rim * 1.2 + spec * uGlow * 2.0);
    } else {
        // Bokeh background bubbles
        float r = length(f);
        float bokeh = smoothstep(0.4, 0.05, r) * (0.5 + 0.5 * sin(t + id.x));
        vec3 bokehCol = hsv2rgb(vec3(fract(id.y * 0.3 + hueShift), 0.5, 0.8));
        col += bokehCol * bokeh * 0.6;
    }
    
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    gl_FragColor = vec4(col, 1.0);
}
