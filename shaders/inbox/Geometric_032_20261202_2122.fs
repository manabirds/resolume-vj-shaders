/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "rotation", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 } ] }*/

vec3 palette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) {
    return a + b*cos( 6.28318*(c*t+d) );
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.2;
    
    float d = length(uv);
    float a = atan(uv.y, uv.x);
    
    float numFold = floor(complexity);
    float sa = mod(a + t * rotation, 6.28318 / numFold) - (3.14159 / numFold);
    vec2 st = vec2(cos(sa), sin(sa)) * d;
    
    vec3 finalColor = vec3(0.0);
    
    for (float i = 0.0; i < 3.0; i++) {
        st = fract(st * 1.5 - 0.5) - 0.5;
        
        float len = length(st) * exp(-length(uv));
        
        vec3 col = palette(len + t + hueShift, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0,0.33,0.67));
        
        len = sin(len * 8.0 + t) / 8.0;
        len = abs(len);
        len = pow(0.01 / len, 1.2);
        
        finalColor += col * len;
    }
    
    finalColor *= glowIntensity * (1.0 - smoothstep(0.0, 1.5, length(uv)));
    finalColor = clamp(finalColor, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, 1.0);
}