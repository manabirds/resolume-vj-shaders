/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vibrant pop festival visual with glossy 3D candy hearts, stars, and bokeh bubbles.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float sdHeart(vec2 p) {
    p.y -= 0.1;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(-0.5, 0.5), p - vec2(-0.5, 0.5)))) * sign(x - y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv * uScale;
    p.y += sin(t + p.x * 0.5) * 0.2;
    vec2 ip = fract(p) - 0.5;
    
    float hDist = sdHeart(ip * 1.5);
    float heart = smoothstep(0.05, 0.0, hDist);
    
    float sparkle = abs(ip.x * ip.y);
    float star = smoothstep(0.02, 0.0, sparkle);
    
    float kick = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    vec3 pink = vec3(1.0, 0.3, 0.7);
    vec3 yellow = vec3(1.0, 0.9, 0.2);
    vec3 cyan = vec3(0.2, 0.9, 1.0);
    
    col += pink * heart * (1.2 + kick);
    col += yellow * star * uGlow;
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
