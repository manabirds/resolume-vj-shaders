/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A high-detail sci-fi reactor core features counter-rotating multi-layer gears with metallic specular highlights and neon rim lighting.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uGearScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uMetallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 6.28 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uGearScale;
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Counter-rotating gear tooth patterns
    float gear1 = sin(a * 12.0 + t) * 0.5 + 0.5;
    float gear2 = sin(a * 16.0 - t * 1.5) * 0.5 + 0.5;
    float mask1 = smoothstep(0.35, 0.37, r) * (1.0 - smoothstep(0.55, 0.57, r));
    float mask2 = smoothstep(0.58, 0.60, r) * (1.0 - smoothstep(0.75, 0.77, r));
    
    float pattern = (gear1 * mask1 + gear2 * mask2);
    
    // 2.5D normal lighting simulation
    vec2 lightDir = vec2(cos(uLightAngle + t), sin(uLightAngle + t));
    float normalShade = dot(normalize(uv), lightDir) * 0.5 + 0.5;
    
    vec3 col = primaryColor.rgb * pattern * (normalShade * uMetallic + 0.3);
    
    // Core plasma center
    float core = smoothstep(0.3, 0.0, r) * (0.8 + 0.2 * sin(t * 4.0 + audioBass * 3.0));
    col += vec3(0.9, 0.3, 1.0) * core;
    
    // Ambient rim light
    float rim = smoothstep(0.74, 0.76, r) * uGlow;
    col += vec3(0.2, 0.9, 1.0) * rim;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
