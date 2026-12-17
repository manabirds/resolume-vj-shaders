/*{ "ISFVSN": "2.0", "CATEGORIES": [ "Geometric" ], "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.9, 1.0, 1.0] } ] }*/
vec3 palette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) {
    return a + b*cos( 6.28318*(c*t+d) );
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.2, 8.0) * 0.785398;
    
    vec2 uv0 = uv;
    vec3 finalColor = vec3(0.0);
    
    float audioBoost = 0.5 + 1.5 * audioBass;
    
    for (float i = 0.0; i < 3.0; i++) {
        uv = fract(uv * scale) - 0.5;
        
        float d = length(uv) * exp(-length(uv0));
        
        vec3 col = palette(length(uv0) + i*0.3 + hueShift + TIME*0.05, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0,0.33,0.67));
        
        d = sin(d*complexity + t + phase*6.2831853)/8.0;
        d = abs(d);
        d = pow(0.01 / d, 1.2);
        
        finalColor += col * d * audioBoost;
    }
    
    finalColor *= primaryColor.rgb * glowIntensity;
    
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}
