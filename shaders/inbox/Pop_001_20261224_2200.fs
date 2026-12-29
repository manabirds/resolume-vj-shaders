/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Layer 4 / Pop & Cute 2.5D Candy Stars and Hearts Visual",
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5},
    {"NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0]}
  ]
}*/
const float PI = 3.14159265;

vec3 palette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) {
    return a + b*cos( 6.28318*(c*t+d) );
}

float sdHeart(vec2 p) {
    p.y -= 0.2;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0)
        return sqrt(dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5))) * sign(p.x);
    float c = x + y;
    return sqrt(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0))) * (c < 0.0 ? -1.0 : 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed * 0.5, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.05, 0.02, 0.1);
    
    // Background glowing waves
    float wave = sin(uv.x * 4.0 + tCircle.x * 3.0) * cos(uv.y * 4.0 + tCircle.y * 3.0);
    col += primaryColor.rgb * (wave * 0.15 + 0.15);
    
    // Floating shapes
    for(int i=0; i<4; i++) {
        float fi = float(i);
        vec2 p = uv;
        float ft = t * (1.0 + fi * 0.2) + fi * 1.57;
        vec2 offset = vec2(sin(ft * 0.7 + fi), cos(ft * 0.5 - fi)) * 0.6;
        vec2 hp = (p - offset);
        
        // Rotate
        float ang = ft * 0.5;
        mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
        hp *= rot;
        
        float d = sdHeart(hp * (1.5 + fi * 0.2));
        float glowMask = smoothstep(0.15, -0.02, d);
        
        vec3 shapeCol = palette(fi * 0.25 + hueShift + tCircle.x * 0.1, 
            vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
            
        // Specular highlight / Rim
        float specular = smoothstep(0.05, -0.05, d - 0.05);
        col = mix(col, shapeCol * (1.0 + specular * 0.8), glowMask * glow);
    }
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
